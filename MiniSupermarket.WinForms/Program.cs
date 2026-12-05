namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Thay đổi Form khởi chạy đầu tiên là FormLogin
            Application.Run(new FormLogin());
        }
    }
}
