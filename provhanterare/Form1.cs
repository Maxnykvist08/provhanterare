namespace provhanterare
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textquastion.Visible = false;
            button1.Visible = false;
            getChoise();
            que.Text = questions[curque];
        }

        string[][] Achoise = [[" ett automatisk schema på maträtter", "känna smärta", "bryta sig in i någon annans dator och ladda ner pokimon Go ", "radera windows(64) filen "], ["Kod som är baserad på bin pollen och näring (kod som går fram och tillbaka)", "Kod som är baserad på matematiska formler (exempel geogibra)", "Kod som är baserad på etter och nollor ", "Det är ett påhittat ord"], ["Gör om källkod till binärkod", "Översätter koden från engelska till svenska ", "Komprimerar en fil till ZIP-fil", "Gör om sting till int i C# "], ["Det är skrivet i tredje person och inte jag form.", "Koden är skriven med objekt och inte funktioner", "Koden består av ”saker” som har data i sig", "Koden är skriven utan text input av användaren."], ["Att skolor använder sig av datorer för att lära ut", "När man skapar en dator som simulerar en situation miljontals gånger till den lär sig hur den gör det på bästa sätt", "När man lär sig hur automatiserade maskiner och hur fungerar", "När man lär sig om datakomponenter"], ["1821 av Charles Babbage", "1941 av Konrad Zuse", "1469 av Stefan Tonstone", "1995 av Brendan Eich"], ["Utvecklingen av pixlar på en skärm dubblas vartannat år", "Utvecklingen av programmerings språk ökar konstant", "Utvecklingen av antalet transistorer som får plats på ett mikrochip fördubblas ungefär vartannat år rätt", "d.\tLika mycket ström som kommer in i en förgrenings punkt kommer alltid ut från en förgrenings pungkt."]];
        string[] questions = ["Vad av följande kan du inte programmera en dator till att göra? ", "Vad betyder binärkod?", "Vad gör en kompilator? ", "Vad menas det med att ett språk är objektorienterat? ", "Vad menas med maskininlärning? ", "När skapades den första programmerbara datorn? ", "Vilket av följande val beskriver Moores lag?", "Kommer Moores lag att följas i framtiden? Motivera!", "Ta ställning till följande seriebild xkcd: Tasks, är exemplet utdaterat?", "Redogör för vad open-source är samt dess nackdelar och fördelar. ", "Varför är det viktigt att hålla en konsekvent kodnings stil? Ex variabelnamngivning m.m.", "Varför behöver applikationer olika versioner för olika operativsystem? ", "Hur har AI påverkat programmeringens möjligheter och begränsningar? "];
        List<string> answer = new List<string>();
        int curque = 0;
        private void nextqua_Click(object sender, EventArgs e)
        {
            que.Text = questions[curque + 1];
            curque++;
            getChoise();
            getChoiseText();
            if (curque == 12)
            {
                nextqua.Visible = false;
                button1.Visible = true;
            }

        }

        private void getChoiseText()
        {
            if (curque <= 6)
            {
                checkBox1.Text = Achoise[curque][0];
                
                checkBox2.Text = Achoise[curque][1];
               
                checkBox3.Text = Achoise[curque][2];
                
                checkBox4.Text = Achoise[curque][3];
               
            }

            else if (curque <= 13)
            {
                tableLayoutPanel1.Visible = false;
                textquastion.Visible = true;
                textquastion.Location = new Point(50, 100);
                textquastion.Text = "";
            }
            if (curque <= 7)
            {
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
                checkBox4.Checked = false;
            }
        }
        private void getChoise()
        {
           
            if (checkBox1.Checked) { answer.Add("1"); }
            if (checkBox2.Checked) { answer.Add("2"); }
            if (checkBox3.Checked) { answer.Add("3"); }
            if (checkBox4.Checked) { answer.Add("4"); }
            if(curque >= 7 && curque <= 13) { answer.Add(textquastion.Text); } 
        }

        private void savebutton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("svaren har sparats du kan nu stänga ner programet");
            StreamWriter sw = File.CreateText("Answers.txt");
            for (int i = 0; i < answer.Count; i++)
            {
                sw.WriteLine(answer[i]);
            }
            sw.Close();
        }
    }
}
