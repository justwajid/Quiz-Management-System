namespace QuizSQL
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using var loginForm = new LoginForm();
                if (loginForm.ShowDialog() != DialogResult.OK || DbHelper.CurrentSession == null)
                {
                    break;
                }

                using var mainForm = new MainForm();
                Application.Run(mainForm);

                // If the user closed the window instead of clicking Sign Out, exit app
                if (!mainForm.SignedOut)
                {
                    break;
                }
            }
        }
    }
}
