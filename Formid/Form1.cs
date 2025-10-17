using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormElements
{
    public partial class Form1 : Form
    {
        TreeView tree;
        Button btn;
        Label lbl;
        PictureBox pic, pic2;
        CheckBox c_btn1, c_btn2, c_btn3, c_btn4, c_btn5;
        RadioButton r_btn1, r_btn2, r_btn3, r_btn4;
        TabControl tabC;
        TabPage tabP1, tabP2, tabP3;
        ListBox lb;
        bool t = true;
        public Form1()
        {

            this.Height = 600;
            this.Width = 800;
            this.Text = "Vorm elementidega";
            tree = new TreeView();
            tree.Dock = DockStyle.Left;
            tree.AfterSelect += Tree_AfterSelect;
            TreeNode tn = new TreeNode("Elemendid");
            tn.Nodes.Add(new TreeNode("Nupp"));
            tn.Nodes.Add(new TreeNode("Silt"));
            tn.Nodes.Add(new TreeNode("Pilt"));
            tn.Nodes.Add(new TreeNode("Märkeruut"));
            tn.Nodes.Add(new TreeNode("Radionupp"));
            tn.Nodes.Add(new TreeNode("Tekstkast-TextBox"));
            tn.Nodes.Add(new TreeNode("Meie Tekst Box!!!!"));
            tn.Nodes.Add(new TreeNode("Kaart"));
            tn.Nodes.Add(new TreeNode("MessageBox"));
            tn.Nodes.Add(new TreeNode("ListBox"));
            tn.Nodes.Add(new TreeNode("DataGridView"));
            tn.Nodes.Add(new TreeNode("MainMenu"));
            tn.Nodes.Add(new TreeNode("Meie TabControl"));


            //nupp
            btn = new Button();
            btn.Text = "Vajuta siia";
            btn.Location = new Point(150, 30);
            btn.Height = 30;
            btn.Width = 100;
            btn.Click += Btn_Click;
            //pealkiri
            lbl = new Label();
            lbl.Text = "Elementide loomine c# abil";
            lbl.Font = new Font("Arial", 24);
            lbl.Size = new Size(400, 30);
            lbl.Location = new Point(150, 0);
            lbl.MouseHover += Lbl_MouseHover;
            lbl.MouseLeave += Lbl_MouseLeave;

            // на ветке в Pilt это PictureBox
            pic = new PictureBox();
            pic.Size = new Size(50, 50);
            pic.Location = new Point(150, 60);
            pic.SizeMode = PictureBoxSizeMode.StretchImage;
            try { pic.Image = Image.FromFile(@"..\..\Images\close_box_red.png"); } catch { }
            pic.DoubleClick += Pic_DoubleClick;

            // на ветке в Pilt это PictureBox2
            pic2 = new PictureBox();
            pic2.Size = new Size(250, 250);
            pic2.Location = new Point(250, 60);
            pic2.SizeMode = PictureBoxSizeMode.StretchImage;
            try { pic2.Image = Image.FromFile(@"..\..\Images2\knopka.jpg"); } catch { }
            pic2.DoubleClick += Pic2_DoubleClick;



            tree.Nodes.Add(tn);
            this.Controls.Add(tree);
        }
        int click = 0;
        //ВТОРАЯ ФУНКЦИЯ ЧТОБЫ ПО ДВОЙНОМУ КЛИКУ РАБОТАЛА СМЕНА КАРТИНКОК. Я СКОПИРОВАЛ И ИЗМЕНИЛ НАЗВАНИЕ НА PIC2X
        private void Pic2_DoubleClick(object sender, EventArgs e)
        {   //Double_Click -> carusel (3-4 images) 1-2-3-4-1-2-3-4-...
            string[] images = { "e34.jpg", "khabib.jpg", "koljan.jpg", "kruzak.jpg" };
            string fail = images[click];
            try { pic2.Image = Image.FromFile(@"..\..\Images2\" + fail); } catch { }
            click++;
            if (click == 4) { click = 0; }
        }

        //ФУНКЦИЯ ДЛЯ ПЕРВОГО PICTURE BOX
        private void Pic_DoubleClick(object sender, EventArgs e)
        {   //Double_Click -> carusel (3-4 images) 1-2-3-4-1-2-3-4-...
            string[] images = { "esimene.jpg", "teine.jpg", "kolmas.jpg" };
            string fail = images[click];
            try { pic.Image = Image.FromFile(@"..\..\Images\" + fail); } catch { }
            click++;
            if (click == 3) { click = 0; }
        }


        private void Lbl_MouseLeave(object sender, EventArgs e)
        {
            lbl.BackColor = Color.Transparent;
            // Убрали перезапуск формы: Form1 Form = new Form1(); Form.Show(); this.Hide();
        }

        private void Lbl_MouseHover(object sender, EventArgs e)
        {
            lbl.BackColor = Color.FromArgb(200, 10, 20);
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            try { using (var soundPlayer = new SoundPlayer(@"..\..\Sound\mixkit.wav")) { soundPlayer.Play(); } } catch { }

            // Если у тебя есть CustomForm - включи эти строки. Пока закомментировал, чтобы код компилировался.
            /*
            CustomForm customMessage = new CustomForm(
               "Minu oma teade",
               "Tee oma valik",
               "Kivi!",
               "Käärid!",
               "Paber!",
               "Vali ise!"
               );
            customMessage.StartPosition = FormStartPosition.CenterParent;
            customMessage.ShowDialog();
            */

            // Временная замена, если нет CustomForm
            MessageBox.Show("Minu oma teade\nTee oma valik", "CustomMessage (fallback)");
        }

        //ЗДЕСЬ ИДЕТ ОТОБРОЖЕНИЕ (Я РАНЕЕ СОЗДАЛ PICTUREBOX2 И ТУТ Я ЕГО ПОКАЗЫВАЮ - PIC2)
        private void Tree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Text == "Nupp")
            {
                if (!this.Controls.Contains(btn)) this.Controls.Add(btn);
            }
            else if (e.Node.Text == "Silt")
            {
                if (!this.Controls.Contains(lbl)) this.Controls.Add(lbl);
            }
            else if (e.Node.Text == "Pilt")
            {
                if (!this.Controls.Contains(pic)) this.Controls.Add(pic);
                if (!this.Controls.Contains(pic2)) this.Controls.Add(pic2);
            }
            else if (e.Node.Text == "Märkeruut")
            {
                //-------------------------------------------------------------------------------------------------------------
                //штучки где можно ставить галочки
                if (c_btn1 == null)
                {
                    c_btn1 = new CheckBox();
                    c_btn1.Text = "Vali mind";
                    c_btn1.Size = new Size(c_btn1.Text.Length * 9, 20);
                    c_btn1.Location = new Point(310, 420);
                    c_btn1.CheckedChanged += C_btn1_CheckedChanged;

                    c_btn2 = new CheckBox();
                    c_btn2.Size = new Size(100, 100);
                    try { c_btn2.Image = Image.FromFile(@"..\..\Images\about.png"); } catch { }
                    c_btn2.Location = new Point(310, 450);


                    c_btn3 = new CheckBox();
                    c_btn3.Size = new Size(100, 100);
                    try { c_btn3.Image = Image.FromFile(@"..\..\Images\vazno.jpg"); } catch { }
                    c_btn3.Location = new Point(250, 250);
                    c_btn3.CheckedChanged += C_btn3_CheckedChanged;

                    c_btn4 = new CheckBox();
                    c_btn4.Text = "Heleda teema";
                    c_btn4.Size = new Size(c_btn4.Text.Length * 9, 20);
                    c_btn4.Location = new Point(150, 60);
                    c_btn4.BackColor = Color.LightGray; //фон
                    c_btn4.CheckedChanged += C_btn4_CheckedChanged;

                    c_btn5 = new CheckBox();
                    c_btn5.Text = "Tumeda teema";
                    c_btn5.Size = new Size(c_btn5.Text.Length * 9, 20);
                    c_btn5.Location = new Point(150, 90);
                    c_btn5.BackColor = Color.Gray; //фон
                    c_btn5.CheckedChanged += C_btn5_CheckedChanged;



                    //Чтобы показывалось ну чтобы видно было
                    this.Controls.Add(c_btn1);
                    this.Controls.Add(c_btn2);
                    this.Controls.Add(c_btn3);
                    this.Controls.Add(c_btn4);
                    this.Controls.Add(c_btn5);
                }
            }
            else if (e.Node.Text == "Radionupp")
            {
                if (r_btn1 == null)
                {
                    r_btn1 = new RadioButton();
                    r_btn1.Text = "Must teema";
                    r_btn1.Location = new Point(200, 420);
                    r_btn2 = new RadioButton();
                    r_btn2.Text = "Valge teema";
                    r_btn2.Location = new Point(200, 440);
                    this.Controls.Add(r_btn1);
                    this.Controls.Add(r_btn2);
                    r_btn1.CheckedChanged += new EventHandler(r_btn_Checked);
                    r_btn2.CheckedChanged += new EventHandler(r_btn_Checked);



                    // мои кнопки
                    r_btn3 = new RadioButton();
                    r_btn3.Text = "BMW";
                    r_btn3.Location = new Point(200, 480);
                    r_btn4 = new RadioButton();
                    r_btn4.Text = "Mercedes";
                    r_btn4.Location = new Point(200, 500);

                    //отоброжение
                    this.Controls.Add(r_btn3);
                    this.Controls.Add(r_btn4);

                    //функции
                    r_btn3.CheckedChanged += new EventHandler(r_btn_Checked2);
                    r_btn4.CheckedChanged += new EventHandler(r_btn_Checked2);
                }
            }
            //-----------------------------------------------------------------------------------------------------
            //Ткустовое окно
            else if (e.Node.Text == "MessageBox")
            {


                MessageBox.Show("MessageBox", "Kõige lihtsam aken");
                var answer = MessageBox.Show("Tahad InputBoxi näha?", "Aken koos nupudega", MessageBoxButtons.YesNo);
                if (answer == DialogResult.Yes)
                {
                    string text = Interaction.InputBox("Sisesta siia mingi tekst", "InputBox", "Mingi tekst");
                    if (MessageBox.Show("Kas tahad tekst saada Tekskastisse?", "Teksti salvestamine", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        lbl.Text = text;
                        Controls.Add(lbl);
                    }
                    else
                    {
                        lbl.Text = "Siis mina lisan oma teksti!";
                        Controls.Add(lbl);
                    }
                }
                else
                {
                    MessageBox.Show("Veel MessageBox", "Kõige lihtsam aken");
                }
            }
            //-----------------------------------------------------------------------------------------------------
            //ЭТО МОЕ !!!
            else if (e.Node.Text == "Meie Tekst Box!!!!")
            {


                MessageBox.Show("MessageBox", "Nikita text aken!");
                var answer = MessageBox.Show("Tahad minu näha?????", "Aken koos nupudega", MessageBoxButtons.YesNo);
                if (answer == DialogResult.Yes)
                {
                    string text = Interaction.InputBox("Räägi kõik oma saladused!", "Saladuste kasti", "Mingi tekst");
                    if (MessageBox.Show("Tahad mulle saladust rääkida?", "Teksti salvestamine", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        lbl.Text = text;
                        Controls.Add(lbl);
                    }
                    else
                    {
                        lbl.Text = "Siis mina lisan oma teksti!";
                        Controls.Add(lbl);
                    }
                }
                else
                {
                    MessageBox.Show("Veel MessageBox", "Kõige lihtsam aken");
                }
            }



            //-----------------------------------------------------------------------------------------------------
            // вкладки по типку сайта
            else if (e.Node.Text == "Kaart")
            {
                if (tabC == null)
                {
                    tabC = new TabControl();
                    tabC.Location = new Point(450, 50);
                    tabC.Size = new Size(300, 200);
                    tabP1 = new TabPage("TTHK");
                    WebBrowser wb = new WebBrowser();
                    try { wb.Url = new Uri("https://www.tthk.ee/"); } catch { }
                    tabP1.Controls.Add(wb);
                    tabP2 = new TabPage("Teine");
                    //Teeme ise!
                    tabP3 = new TabPage("+");
                    tabP3.DoubleClick += TabP3_DoubleClick;
                    tabC.Controls.Add(tabP1);
                    tabC.Controls.Add(tabP2);
                    tabC.Controls.Add(tabP3);
                    this.Controls.Add(tabC);
                    tabC.Selected += TabC_Selected;
                    tabC.DoubleClick += TabC_DoubleClick;
                }
            }

            //-----------------------------------------------------------------------------------------------------
            //мое!!!!!!!!!!!!!!!!!

            else if (e.Node.Text == "Meie TabControl")
            {
                if (tabC == null)
                {
                    tabC = new TabControl();
                    tabC.Location = new Point(150, 50);
                    tabC.Size = new Size(400, 300);

                    // вкладка 1
                    tabP1 = new TabPage("Info minust");

                    Label lblInfo = new Label();
                    lblInfo.Text = "Tere! Mina olen Nikita, ma tahan saada tarkvaraarendajaks.";
                    lblInfo.Location = new Point(20, 20);
                    lblInfo.AutoSize = true;
                    tabP1.Controls.Add(lblInfo);

                    PictureBox pb = new PictureBox();
                    try { pb.Image = Image.FromFile(@"..\..\Images3\vkladka1.jpg"); } catch { }
                    pb.Location = new Point(20, 60);
                    pb.Size = new Size(150, 150);
                    pb.SizeMode = PictureBoxSizeMode.StretchImage;
                    tabP1.Controls.Add(pb);

                    // вкладка 2
                    tabP2 = new TabPage("Meie Kool");

                    Label lbl2 = new Label();
                    lbl2.Text = "See on meie kool:";
                    lbl2.Location = new Point(20, 20);
                    lbl2.AutoSize = true;
                    tabP2.Controls.Add(lbl2);

                    PictureBox pb2 = new PictureBox();
                    try { pb2.Image = Image.FromFile(@"..\..\Images3\TTHK.jpg"); } catch { }
                    pb2.Location = new Point(20, 60);
                    pb2.Size = new Size(300, 150);
                    pb2.SizeMode = PictureBoxSizeMode.StretchImage;
                    tabP2.Controls.Add(pb2);

                    tabP3 = new TabPage("+");
                    tabP3.DoubleClick += TabP3_DoubleClick;


                    tabC.Controls.Add(tabP1);
                    tabC.Controls.Add(tabP2);
                    tabC.Controls.Add(tabP3);

                    this.Controls.Add(tabC);

                    // события
                    tabC.DoubleClick += TabC_DoubleClick;
                }
            }



            //-----------------------------------------------------------------------------------------------------
            else if (e.Node.Text == "ListBox")
            {
                if (lb == null)
                {
                    lb = new ListBox();
                    lb.Items.Add("Talv");
                    lb.Items.Add("Kevad");
                    lb.Items.Add("Suvi");
                    lb.Items.Add("Sügis");
                    lb.Location = new Point(150, 120);
                    lb.SelectedIndexChanged += Lb_SelectedIndexChanged;
                    this.Controls.Add(lb);
                }
            }


            else if (e.Node.Text == "DataGridView")
            {
                DataSet ds = new DataSet("XML fail. Menüü");
                try { ds.ReadXml(@"..\..\Images\menu.xml"); } catch { }
                DataGridView dg = new DataGridView();
                dg.Width = 400;
                dg.Height = 160;
                dg.Location = new Point(150, 250);
                dg.AutoGenerateColumns = true;
                dg.DataSource = ds;
                dg.DataMember = "food";
                this.Controls.Add(dg);
            }
            else if (e.Node.Text == "MainMenu")
            {
                MainMenu menu = new MainMenu();
                MenuItem menuFile = new MenuItem("File");

                // Paatk välja
                menuFile.MenuItems.Add("Exit", new EventHandler(menuFile_Exit_Select));

                // Paatk "Info programmi kohta"
                menuFile.MenuItems.Add("Info programmi kohta", new EventHandler(MenuAbout_Select));

                // Paatk "Kontakt"
                menuFile.MenuItems.Add("Kontakt", new EventHandler(MenuContact_Select));

                menu.MenuItems.Add(menuFile);
                this.Menu = menu;
            }
        }


        private void Lb_SelectedIndexChanged(object sender, EventArgs e)
        {

            switch (lb.SelectedItem.ToString())
            {
                case "Talv":
                    tree.BackColor = Color.Blue;
                    this.BackColor = Color.Gray;
                    break;
                case "Kevad":
                    tree.BackColor = Color.LightGreen;
                    this.BackColor = Color.Gray;
                    break;
                case "Suvi":
                    tree.BackColor = Color.LightGreen;
                    this.BackColor = Color.LightPink;
                    break;
                case "Sügis":
                    tree.BackColor = Color.Orange;
                    this.BackColor = Color.LightGray;
                    break;
            }
        }

        //-------------тут для меню все---------------------------------------------------------------------------------
        private void menuFile_Exit_Select(object sender, EventArgs e)
        {
            this.Close(); // sulgeb akna
        }

        private void MenuAbout_Select(object sender, EventArgs e)
        {
            MessageBox.Show("Programm on loodud Nikita poolt C# elementide demonstreerimiseks.", "Info programmi kohta");
        }

        private void MenuContact_Select(object sender, EventArgs e)
        {
            MessageBox.Show("Minuga saab ühendust e-posti aadressil:\nnikita.orlenko234@gmail.com", "Kontakt");
        }



        private void TabC_Selected(object sender, TabControlEventArgs e)
        {
            //this.tabC.TabPages.Clear();
            this.tabC.TabPages.Remove(tabC.SelectedTab);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void TabC_DoubleClick(object sender, EventArgs e)
        {
            string title = "tabP" + (tabC.TabCount - 1).ToString();
            TabPage tb = new TabPage(title);

            tabC.TabPages.Add(tb);
        }

        private void TabP3_DoubleClick(object sender, EventArgs e)
        {
            string title = "tabP" + (tabC.TabCount + 1).ToString();
            TabPage tb = new TabPage(title);
            tabC.TabPages.Add(tb);
        }
        //-------------------------------------------------------------------------------------
        //Радио кнопки
        private void r_btn_Checked(object sender, EventArgs e)
        {
            if (r_btn1 != null && r_btn1.Checked)
            {
                this.BackColor = Color.Black;
                r_btn2.ForeColor = Color.White;
                r_btn1.ForeColor = Color.White;
            }
            else if (r_btn2 != null && r_btn2.Checked)
            {
                this.BackColor = Color.White;
                r_btn2.ForeColor = Color.Black;
                r_btn1.ForeColor = Color.Black;
            }
        }

        //Радио кнопки мои
        private void r_btn_Checked2(object sender, EventArgs e)
        {
            if (r_btn3 != null && r_btn3.Checked)
            {
                try { pic.Image = Image.FromFile(@"..\..\Images3\bmw.jpg"); } catch { }
            }
            else if (r_btn4 != null && r_btn4.Checked)
            {
                try { pic.Image = Image.FromFile(@"..\..\Images3\mercedes.jpg"); } catch { }
            }
        }
        //-------------------------------------------------------------------------------------



        private void C_btn1_CheckedChanged(object sender, EventArgs e)
        {
            if (t)
            {
                this.Size = new Size(1000, 1000);
                if (pic != null) pic.BorderStyle = BorderStyle.Fixed3D;
                c_btn1.Text = "Teeme väiksem";
                c_btn1.Font = new Font("Arial", 36, FontStyle.Bold);
                t = false;
            }
            else
            {
                this.Size = new Size(700, 500);
                c_btn1.Text = "Suurendame";
                c_btn1.Font = new Font("Arial", 36, FontStyle.Regular);
                t = true;
            }
        }
        //-----------------------------------------------------------------------------------------
        //функуия для чекбокса 3 чтобы при нажатии красный цвет был в бэкграунде
        private void C_btn3_CheckedChanged(object sender, EventArgs e)
        {
            if (c_btn3 != null && c_btn3.Checked)
            {
                this.BackColor = Color.Red;
            }
            else
            {
                this.BackColor = SystemColors.Control;
            }
        }
        //функуия для чекбокса 4 и 5 чтобы при нажатии темная или свтелая тема была


        private void C_btn4_CheckedChanged(object sender, EventArgs e)
        {
            if (c_btn4 != null && c_btn4.Checked)
            {
                this.BackColor = Color.LightGray;
                //  снять выделение с темного чтобы не конфликтовали
                if (c_btn5 != null) c_btn5.Checked = false;
            }
            else
            {
                // Если чекбокс снят, можно вернуть стандартный фон
                this.BackColor = SystemColors.Control;
            }
        }

        private void C_btn5_CheckedChanged(object sender, EventArgs e)
        {
            if (c_btn5 != null && c_btn5.Checked)
            {
                this.BackColor = Color.Gray;
                // убрал выделение с светлого чтобы не было одновременно двух режимов
                if (c_btn4 != null) c_btn4.Checked = false;
            }
            else
            {
                // стандарт цвет если отключили
                this.BackColor = SystemColors.Control;
            }
        }
    }
}
