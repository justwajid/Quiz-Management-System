using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuizSQL.Views
{
    public partial class ExamPortalControl : UserControl
    {
        private class ExamQuestion
        {
            public int QuestionID { get; set; }
            public string Text { get; set; } = "";
            public string OptionA { get; set; } = "";
            public string OptionB { get; set; } = "";
            public string OptionC { get; set; } = "";
            public string OptionD { get; set; } = "";
            public int Marks { get; set; }
        }

        private readonly MainForm? mainForm;

        // Runtime exam state
        private int activeAttemptId;
        private int secondsLeft;
        private List<ExamQuestion> questions = new();
        private readonly Dictionary<int, string> selectedAnswers = new();
        private int currentIndex = 0;
        private bool suppressOptionEvent = false;

        public ExamPortalControl() : this(null)
        {
        }

        public ExamPortalControl(MainForm? mainForm)
        {
            this.mainForm = mainForm;
            InitializeComponent();
            DbHelper.StyleGrid(gridInProgress);

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            ShowStage("lobby");
            LoadLobby();
        }

        private void ShowStage(string stage)
        {
            pnlLobby.Visible = stage == "lobby";
            pnlExam.Visible = stage == "exam";
            pnlCompleted.Visible = stage == "completed";
        }

        private void BtnPrev_Click(object? sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                RenderQuestion();
            }
        }

        private void BtnNext_Click(object? sender, EventArgs e)
        {
            if (currentIndex < questions.Count - 1)
            {
                currentIndex++;
                RenderQuestion();
            }
        }

        private void BtnViewAll_Click(object? sender, EventArgs e)
        {
            mainForm?.NavigateTo("results");
        }

        private void BtnBack_Click(object? sender, EventArgs e)
        {
            LoadLobby();
            ShowStage("lobby");
        }

        private void LoadLobby()
        {
            try
            {
                int studentId = DbHelper.CurrentSession?.StudentID ?? 0;

                var qzDt = DbHelper.Query(
                    "SELECT QuizID, Title + ' (' + CAST(TotalMarks AS VARCHAR) + ' marks · ' + CAST(Duration AS VARCHAR) + ' min)' AS Label " +
                    "FROM QUIZ WHERE Status = 'Active' ORDER BY QuizID DESC"
                );
                cmbQuizzes.DisplayMember = "Label";
                cmbQuizzes.ValueMember = "QuizID";
                cmbQuizzes.DataSource = qzDt;

                gridInProgress.DataSource = DbHelper.Query(
                    "SELECT qa.AttemptID, qa.QuizID, q.Title AS [Quiz], q.Duration, qa.StartTime " +
                    "FROM QUIZ_ATTEMPT qa JOIN QUIZ q ON qa.QuizID = q.QuizID " +
                    "WHERE qa.StudentID = @StudentID AND qa.Status = 'In Progress'",
                    new SqlParameter("@StudentID", studentId)
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            if (cmbQuizzes.SelectedValue == null)
            {
                MessageBox.Show("No active quiz available.");
                return;
            }
            int quizId = Convert.ToInt32(cmbQuizzes.SelectedValue);
            int studentId = DbHelper.CurrentSession?.StudentID ?? 0;

            try
            {
                DbHelper.ExecuteProc(
                    "StartQuizAttempt",
                    new SqlParameter("@QuizID", quizId),
                    new SqlParameter("@StudentID", studentId),
                    new SqlParameter("@StartTime", DateTime.Now)
                );

                int attemptId = Convert.ToInt32(DbHelper.Scalar(
                    "SELECT AttemptID FROM QUIZ_ATTEMPT WHERE QuizID = @QuizID AND StudentID = @StudentID",
                    new SqlParameter("@QuizID", quizId),
                    new SqlParameter("@StudentID", studentId)
                ));

                var qzRow = DbHelper.Query("SELECT Title, Duration FROM QUIZ WHERE QuizID = @QuizID", new SqlParameter("@QuizID", quizId)).Rows[0];
                EnterExam(attemptId, quizId, Convert.ToString(qzRow["Title"]) ?? "Quiz", Convert.ToInt32(qzRow["Duration"]));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cannot Start Attempt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnResume_Click(object? sender, EventArgs e)
        {
            if (gridInProgress.CurrentRow == null) return;
            int attemptId = Convert.ToInt32(gridInProgress.CurrentRow.Cells["AttemptID"].Value);
            int quizId = Convert.ToInt32(gridInProgress.CurrentRow.Cells["QuizID"].Value);
            string title = Convert.ToString(gridInProgress.CurrentRow.Cells["Quiz"].Value) ?? "Quiz";
            int duration = Convert.ToInt32(gridInProgress.CurrentRow.Cells["Duration"].Value);

            EnterExam(attemptId, quizId, title, duration);
        }

        private void EnterExam(int attemptId, int quizId, string quizTitle, int durationMins)
        {
            var qDt = DbHelper.Query(
                "SELECT QuestionID, QuestionText, OptionA, OptionB, OptionC, OptionD, Marks " +
                "FROM dbo.fn_GetQuizQuestions(@QuizID) ORDER BY QuestionOrder ASC",
                new SqlParameter("@QuizID", quizId)
            );

            if (qDt.Rows.Count == 0)
            {
                MessageBox.Show("This quiz has no questions assigned.");
                return;
            }

            questions = new List<ExamQuestion>();
            foreach (DataRow r in qDt.Rows)
            {
                questions.Add(new ExamQuestion
                {
                    QuestionID = Convert.ToInt32(r["QuestionID"]),
                    Text = Convert.ToString(r["QuestionText"]) ?? "",
                    OptionA = Convert.ToString(r["OptionA"]) ?? "",
                    OptionB = Convert.ToString(r["OptionB"]) ?? "",
                    OptionC = Convert.ToString(r["OptionC"]) ?? "",
                    OptionD = Convert.ToString(r["OptionD"]) ?? "",
                    Marks = Convert.ToInt32(r["Marks"])
                });
            }

            selectedAnswers.Clear();
            var existing = DbHelper.Query(
                "SELECT QuestionID, SelectedOption FROM ATTEMPT_ANSWER WHERE AttemptID = @Id",
                new SqlParameter("@Id", attemptId)
            );
            foreach (DataRow r in existing.Rows)
            {
                string opt = (Convert.ToString(r["SelectedOption"]) ?? "").Trim();
                if (!string.IsNullOrEmpty(opt))
                {
                    selectedAnswers[Convert.ToInt32(r["QuestionID"])] = opt;
                }
            }

            activeAttemptId = attemptId;
            currentIndex = 0;
            secondsLeft = durationMins * 60;
            lblExamTitle.Text = quizTitle;
            UpdateTimerLabel();

            countdownTimer.Start();
            RenderQuestion();
            ShowStage("exam");
        }

        private void RenderQuestion()
        {
            var q = questions[currentIndex];
            lblQuestionMeta.Text = $"Question {currentIndex + 1} of {questions.Count}  ·  {q.Marks} marks";
            lblQuestionText.Text = q.Text;

            suppressOptionEvent = true;
            rbA.Text = $"A.  {q.OptionA}";
            rbB.Text = $"B.  {q.OptionB}";
            rbC.Text = $"C.  {q.OptionC}";
            rbD.Text = $"D.  {q.OptionD}";

            selectedAnswers.TryGetValue(q.QuestionID, out var chosen);
            rbA.Checked = chosen == "A";
            rbB.Checked = chosen == "B";
            rbC.Checked = chosen == "C";
            rbD.Checked = chosen == "D";
            suppressOptionEvent = false;

            btnPrev.Enabled = currentIndex > 0;
            btnNext.Enabled = currentIndex < questions.Count - 1;
            progressExam.Value = questions.Count > 0
                ? (int)Math.Round((double)selectedAnswers.Count / questions.Count * 100)
                : 0;
        }

        private void Option_CheckedChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            if (suppressOptionEvent || sender is not RadioButton rb || !rb.Checked || questions.Count == 0) return;

            string option = Convert.ToString(rb.Tag) ?? "";
            int qId = questions[currentIndex].QuestionID;

            selectedAnswers[qId] = option;
            progressExam.Value = (int)Math.Round((double)selectedAnswers.Count / questions.Count * 100);

            try
            {
                DbHelper.ExecuteProc(
                    "SubmitAnswer",
                    new SqlParameter("@AttemptID", activeAttemptId),
                    new SqlParameter("@QuestionID", qId),
                    new SqlParameter("@SelectedOption", option)
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save answer: " + ex.Message);
            }
        }

        private void CountdownTimer_Tick(object? sender, EventArgs e)
        {
            if (secondsLeft > 0)
            {
                secondsLeft--;
                UpdateTimerLabel();
            }
            else
            {
                countdownTimer.Stop();
            }
        }

        private void UpdateTimerLabel()
        {
            int mins = secondsLeft / 60;
            int secs = secondsLeft % 60;
            lblTimer.Text = $"{mins:00}:{secs:00}";
            lblTimer.ForeColor = secondsLeft <= 30 ? DbHelper.RedText : DbHelper.SlateDark;
        }

        private void BtnSubmit_Click(object? sender, EventArgs e)
        {
            countdownTimer.Stop();
            try
            {
                DbHelper.ExecuteProc(
                    "SubmitQuizAttempt",
                    new SqlParameter("@AttemptID", activeAttemptId),
                    new SqlParameter("@SubmitTime", DateTime.Now)
                );

                var dt = DbHelper.Query("SELECT * FROM RESULT WHERE AttemptID = @Id", new SqlParameter("@Id", activeAttemptId));
                if (dt.Rows.Count > 0)
                {
                    var r = dt.Rows[0];
                    lblResultSummary.Text =
                        $"Outcome:  {r["ResultStatus"]}\n" +
                        $"Score:    {r["ObtainedMarks"]} / {r["TotalMarks"]} marks\n" +
                        $"Percentage: {r["Percentage"]}%\n" +
                        $"Correct Answers: {r["CorrectAnswers"]} of {r["TotalQuestions"]}";
                }
                ShowStage("completed");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Submit Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
