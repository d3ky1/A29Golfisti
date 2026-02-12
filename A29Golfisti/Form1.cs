using MySql.Data.MySqlClient;
using System.Security.Cryptography.X509Certificates;

namespace A29Golfisti
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            comboBox2.SelectedIndex = 0;

            string konekcija = "server=localhost;user=root;password=;database=golfistidatabase;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            conn.Open();
            try
            {
                int id;

                string select = "SELECT * FROM igrac";
                MySqlCommand cmd = new MySqlCommand(select, conn);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    comboBox1.Items.Add(Convert.ToString(dr["igracid"]));
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
            grad();
            button3.Visible = false;
            button2.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string konekcija = "server=localhost;user=root;password=;database=golfistidatabase;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            conn.Open();
            try
            {
                int id;
                string ime;
                string prezime;
                string adresa;
                int gradid;
                string email;
                string telefon;
                string select = "SELECT igracid,ime,prezime,adresa, gradid, email, telefon  FROM igrac";
                MySqlCommand cmd = new MySqlCommand(select, conn);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    id = Convert.ToInt32(dr["igracid"]);
                    ime = Convert.ToString(dr["ime"]);
                    prezime = Convert.ToString(dr["prezime"]);
                    adresa = Convert.ToString(dr["adresa"]);
                    gradid = Convert.ToInt32(dr["gradid"]);
                    email = Convert.ToString(dr["email"]);
                    telefon = Convert.ToString(dr["telefon"]);

                    listBox1.Items.Add($"{id,-25} {ime,-25} {prezime,-30} {adresa,-35} {gradid,-15} {email,-37} {telefon,-15}");

                }



            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
        }

        public string Join(int id)
        {
            string gradstr = "";
            string konekcija = "server=localhost;user=root;password=;database=golfistidatabase;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            conn.Open();
            try
            {

                string sql = "SELECT g.grad FROM igrac as i INNER JOIN grad g ON i.gradid = g.gradid WHERE igracid=@igracid ";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@igracid", id);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    gradstr = Convert.ToString(dr["grad"]);
                }
                ;

            }
            catch
                (Exception ex)
            {


                MessageBox.Show($"{ex}");




            }
            return gradstr;
        }

        public void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;
            string lista = listBox1.SelectedItem.ToString();
            string[] delovi = lista.Split(" ");
            int id = Convert.ToInt32(delovi[0]);
            string grad = Join(id);

            string konekcija = "server=localhost;user=root;password=;database=golfistidatabase;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            conn.Open();
            try
            {

                string select = "SELECT ime,prezime,adresa, gradid, email, telefon  FROM igrac WHERE igracid=@igracid";
                MySqlCommand cmd = new MySqlCommand(select, conn);
                cmd.Parameters.AddWithValue("@igracid", id);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {

                    string ime2 = Convert.ToString(dr["ime"]);
                    string prezime = Convert.ToString(dr["prezime"]);
                    string adresa = Convert.ToString(dr["adresa"]);

                    string email = Convert.ToString(dr["email"]);
                    string telefon = Convert.ToString(dr["telefon"]);


                    comboBox1.Text = id.ToString();
                    textBox1.Text = ime2;
                    textBox2.Text = prezime;
                    textBox3.Text = adresa;
                    comboBox2.Text = grad.ToString();
                    textBox5.Text = email;
                    textBox4.Text = telefon.ToString();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
            textBox1.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox4.ReadOnly = true;
            textBox5.ReadOnly = true;


        }



        private void button1_Click(object sender, EventArgs e)
        {

            listBox1.ClearSelected();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            comboBox2.SelectedIndex = 0;
            textBox1.ReadOnly = false;
            textBox2.ReadOnly = false;
            textBox3.ReadOnly = false;
            textBox4.ReadOnly = false;
            textBox5.ReadOnly = false;
            label15.Text = "Unesite podatke o novom igraču";
            comboBox1.Enabled = false;
            comboBox1.SelectedIndex = -1;
            button3.Visible = true;
            button2.Visible = true;


        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1) return;
            string konekcija = "server=localhost;user=root;password=;database=golfistidatabase;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            conn.Open();
            try
            {
                int id = Convert.ToInt32(comboBox1.Text);
                string grad = Join(id);
                string select = "SELECT * FROM igrac WHERE igracid=@igracid";
                MySqlCommand cmd = new MySqlCommand(select, conn);
                cmd.Parameters.AddWithValue("@igracid", comboBox1.Text);
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string ime2 = Convert.ToString(dr["ime"]);
                    string prezime = Convert.ToString(dr["prezime"]);
                    string adresa = Convert.ToString(dr["adresa"]);

                    string email = Convert.ToString(dr["email"]);
                    string telefon = Convert.ToString(dr["telefon"]);


                    comboBox1.Text = id.ToString();
                    textBox1.Text = ime2;
                    textBox2.Text = prezime;
                    textBox3.Text = adresa;
                    comboBox2.Text = grad.ToString();
                    textBox5.Text = email;
                    textBox4.Text = telefon.ToString();
                }

                textBox1.ReadOnly = true;
                textBox2.ReadOnly = true;
                textBox3.ReadOnly = true;
                textBox4.ReadOnly = true;
                textBox5.ReadOnly = true;


            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
        }

        public void grad()
        {
            string konekcija = "server=localhost;user=root;password=;database=golfistidatabase;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            conn.Open();
            try
            {

                string select = "SELECT grad,gradid FROM grad";
                MySqlCommand cmd = new MySqlCommand(select, conn);

                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    comboBox2.Items.Add(Convert.ToString(dr["grad"]));
                    comboBox2.DisplayMember = Convert.ToString(dr["grad"]);
                    comboBox2.ValueMember = Convert.ToString(dr["gradid"]);


                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }



        }

        private void button3_Click(object sender, EventArgs e)
        {
            string konekcija = "server=localhost;user=root;password=;database=golfistidatabase;";
            MySqlConnection conn = new MySqlConnection(konekcija);
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "" && textBox5.Text != "" && comboBox2.SelectedIndex != 0)
            {
                conn.Open();
                try
                {
                    string insert = "INSERT INTO igrac (ime,prezime,adresa,gradid,email,telefon) VALUES(@ime,@prezime,@adresa,@gradid,@email,@telefon)";
                    MySqlCommand cmd = new MySqlCommand(insert, conn);
                    cmd.Parameters.AddWithValue("@ime", textBox1.Text);
                    cmd.Parameters.AddWithValue("@prezime", textBox2.Text);
                    cmd.Parameters.AddWithValue("@adresa", textBox3.Text);
                    cmd.Parameters.AddWithValue("@gradid", comboBox2.SelectedIndex);
                    cmd.Parameters.AddWithValue("@email", textBox5.Text);
                    cmd.Parameters.AddWithValue("@telefon", textBox4.Text);
                    int p = cmd.ExecuteNonQuery();
                    if (p > 0)
                    {
                        listBox1.Items.Clear();
                        Form1_Load(sender, e);
                        MessageBox.Show($"Igrač uspešno dodat!");
                    }



                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex}");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.ClearSelected();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            comboBox2.SelectedIndex = 0;
            textBox1.ReadOnly = false;
            textBox2.ReadOnly = false;
            textBox3.ReadOnly = false;
            textBox4.ReadOnly = false;
            textBox5.ReadOnly = false;
            label15.Text = "Podaci selektovanog igrača";
            comboBox1.Enabled = true;
            comboBox1.SelectedIndex = -1;
            button3.Visible = false;
            button2.Visible = false;
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Oaplikaciji oap = new Oaplikaciji();
            this.Hide();
            oap.Show();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Analiza analiza = new Analiza();
            this.Hide();
            analiza.Show();
        }
    }
}
       