using System;
using System.Windows.Forms;
using SchoolSystem.Forms;

namespace SchoolSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                DatabaseInitializer.Initialize();
                var services = new AppServices();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new LoginForm(services));
            }
            catch (Exception ex)
            {
                MessageBox.Show("启动失败：" + ex.Message + "\n\n" + ex.StackTrace, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
