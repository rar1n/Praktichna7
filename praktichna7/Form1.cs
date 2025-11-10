namespace praktichna7
{
    public partial class Form1 : Form
    {
        private int[] n = new int[15];
        public Form1()
        {
            InitializeComponent();
        }

        private void btnG_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            for (int i = 0; i < n.Length; i++)
            {
                n[i] = rnd.Next(1, 100);
            }
            lbP.Items.Clear();
            lbN.Items.Clear();
            tbMas.Text = string.Join(", ", n);
        }

        private void btnP_Click(object sender, EventArgs e)
        {
            Thread t0 = new Thread(PrintPIndxElmnt);
            Thread t1 = new Thread(PrintNIndxSqrs);
            t0.Start();
            t1.Start();
        }
        private void PrintPIndxElmnt()
        {
            for (int i = 0; i < n.Length; i += 2)
            {
                lbP.Invoke(new Action(() =>
                {
                    lbP.Items.Add($"²νδεκρ {i}: {n[i]}");
                }));
                Thread.Sleep(100);
            }
        }
        private void PrintNIndxSqrs()
        {
            for (int i = 1; i < n.Length; i += 2)
            {
                int sqr = n[i] * n[i];
                lbN.Invoke(new Action(() =>
                {
                    lbN.Items.Add($"²νδεκρ {i}: {sqr}");
                }));
                Thread.Sleep(100);
            }
        }
    }
}
