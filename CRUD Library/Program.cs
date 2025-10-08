namespace CRUD_Library
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main ()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new Create());
            // Application.Run(new Update());
            //  Application.Run(new Read());
            //  Application.Run(new DataBinding());
            // Application.Run(new Delete());
            //   Application.Run(new CRUDStoredProcedure());
            // Application.Run(new ComboBoxGetData());
            Application.Run(new BackUpDbButton());


        }
    }
}