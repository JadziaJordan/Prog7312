namespace DoublyLinkedList
{
    public partial class Form1 : Form
    {
        private SongManagment<Song> songList = new SongManagment<Song>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void SongLbl_Click(object sender, EventArgs e)
        {

        }

        private void ListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListMethod();
        }

        private void SongTxtb_TextChanged(object sender, EventArgs e)
        {
            //input for the song name goes here 
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //input for the artist 
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            string songName = SongTxtb.Text;
            string artistName = textBox1.Text;

            if (!string.IsNullOrWhiteSpace(songName) && !string.IsNullOrWhiteSpace(artistName))
            {
                Song newSong = new Song(songName, artistName);
                songList.Add(newSong);
                // UpdateListBox();

                SongTxtb.Clear();
                textBox1.Clear();
                ListMethod();

            }
            else
            {
                MessageBox.Show("Please enter both song name and artist.");
            } //this is the button tht actually adds it 
        }


        public void ListMethod()

        {
            ListBox.Items.Clear(); // Clear current items
            var songs = songList.GetAll();

            foreach (var song in songs)
            {
                ListBox.Items.Add(song.ToString());
            }
        }

        public void PlayingLabel()
        {
            var playingsong = songList.GetHead();
            if (playingsong != null)
            {
                CurrentLbl.Text = playingsong.ToString();

            }
        }

        private void CurrentLbl_Click(object sender, EventArgs e)
        {

        }

        private void NextBtn_Click(object sender, EventArgs e) //connect to skip and what ever it returns the lable 
        {
            string JSong = CurrentLbl.Text;
            var skippedSong = songList.Skip(JSong);
            if (skippedSong != null)
            {
                CurrentLbl.Text = skippedSong.ToString();
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlayingLabel();

        }

        private void PrevBtn_Click(object sender, EventArgs e)
        {
            string MSong = CurrentLbl.Text;
            var LastSong = songList.Previous(MSong);
            if (LastSong != null)
            {
                CurrentLbl.Text = LastSong.ToString();
            }

        }
    }
}
