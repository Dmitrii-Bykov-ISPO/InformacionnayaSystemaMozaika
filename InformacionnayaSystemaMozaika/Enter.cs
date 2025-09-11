
namespace Предприятие_Мозайка
{
    public partial class Enter : Form
    {
        public Enter()
        {
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var LoginForm = new LoginForm(); 
            LoginForm.ShowDialog();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var ApplicationsForm = new DataViewForm("Applications", null);
            ApplicationsForm.Show();
        }
    }
}
