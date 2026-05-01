//**********************************************************************************
//**                        STUDENT NAME: AHMET YİĞİT                             **
//**                        STUDENT NUMBER: B231202049                            **
//**********************************************************************************




using System;
using System.Windows.Forms;


namespace b231202049
{
    static class Program
    {
        // Uygulamayı başlatan ana metot
        [STAThread]
        static void Main()
        {
            // Görsel stilleri etkinleştiriyorum
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Ana formu (Form1) çalıştırıyorum
            Application.Run(new Form1());
        }
    }
}