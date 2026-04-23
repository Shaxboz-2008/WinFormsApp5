namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        private int score = 0;
        private int currentInterval = 1000;
        private const int minInterval = 200;
        private const int intervalDecrement = 50;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            currentInterval = 1000;
            timerMove.Interval = currentInterval;
            timerMove.Enabled = true;

            MoveCockroachToRandomPosition();
        }

        private void MoveCockroachToRandomPosition()
        {
            if (pictureBoxCockroach == null) return;

            int maxX = this.ClientSize.Width - pictureBoxCockroach.Width;
            int maxY = this.ClientSize.Height - pictureBoxCockroach.Height;

            if (maxX < 0) maxX = 0;
            if (maxY < 0) maxY = 0;

            int newX = random.Next(0, maxX + 1);
            int newY = random.Next(0, maxY + 1);

            pictureBoxCockroach.Location = new Point(newX, newY);
        }

        private void timerMove_Tick(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("Тик таймера");
            MoveCockroachToRandomPosition();
        }

        private void pictureBoxCockroach_Click(object sender, EventArgs e)
        {
            score++;
            labelScore.Text = $"Попаданий: {score}";

            int newInterval = currentInterval - intervalDecrement;
            if (newInterval >= minInterval)
            {
                currentInterval = newInterval;
                timerMove.Interval = currentInterval;
            }
            else
            {
                timerMove.Interval = minInterval;
                currentInterval = minInterval;
            }

            MoveCockroachToRandomPosition();
        }

    }
}
