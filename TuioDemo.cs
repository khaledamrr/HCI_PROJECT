using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Collections.Generic;
using System.Collections;
using System.Threading;
using TUIO;
using System.Media;
using System.Diagnostics;

public class TuioDemo : Form , TuioListener
	{
		private TuioClient client;
		private Dictionary<long,TuioObject> objectList;
		private Dictionary<long,TuioCursor> cursorList;
		private Dictionary<long,TuioBlob> blobList;

		public static int width, height;
		private int window_width =  640;
		private int window_height = 480;
		private int window_left = 0;
		private int window_top = 0;
		private int screen_width = Screen.PrimaryScreen.Bounds.Width;
		private int screen_height = Screen.PrimaryScreen.Bounds.Height;

		private bool fullscreen;
		private bool verbose;
        private Image back1, back2, back3, char1, char2, char3, char4;
		string wordText = "";
		int wordsUnlocked = 0;
        bool appleLearned = false;
        bool bananaLearned = false;
        bool carLearned = false;
        bool dogLearned = false;
        bool appleSoundPlayed = false;
        bool bananaSoundPlayed = false;
        bool carSoundPlayed = false;
        bool dogSoundPlayed = false; 
        string letterText = "";
        string debugAngleText = "";
        bool isLearningMode = false;
        bool hasLoggedIn = false;
        SoundPlayer appleSound;
        SoundPlayer bananaSound;
        SoundPlayer carSound;
        SoundPlayer dogSound;
        Image bgAlphabet;
        Image iconABC;
        Image iconApple;
        Image kidImage;


    Rectangle letterBox;
	    Rectangle wordBox;
	    Rectangle imageBox;


		Font font = new Font("Arial", 10.0f);
		SolidBrush fntBrush = new SolidBrush(Color.White);
		SolidBrush bgrBrush = new SolidBrush(Color.FromArgb(0,0,64));
		SolidBrush curBrush = new SolidBrush(Color.FromArgb(192, 0, 192));
		SolidBrush objBrush = new SolidBrush(Color.FromArgb(64, 0, 0));
		SolidBrush blbBrush = new SolidBrush(Color.FromArgb(64, 64, 64));
		Pen curPen = new Pen(new SolidBrush(Color.Blue), 1);

		public TuioDemo(int port) {
		
			verbose = false;
			fullscreen = false;
			width = window_width;
			height = window_height;

			this.ClientSize = new System.Drawing.Size(width, height);
			this.Name = "TuioDemo";
			this.Text = "TuioDemo";
			back1 = Image.FromFile("back1.jpg");
			back2 = Image.FromFile("back2.jpg");
			back3 = Image.FromFile("back3.jpg");
			char1 = Image.FromFile("char1.png");
			char2 = Image.FromFile("char2.png");
			char3 = Image.FromFile("char3.png");
            char4 = Image.FromFile("char4.png");

            bgAlphabet = Image.FromFile("alphabet_bg.jpg");
            iconABC = Image.FromFile("icon_abc.png");
            iconApple = Image.FromFile("icon_apple.png");
            kidImage = Image.FromFile("kid.png"); // optional
            this.Closing+=new CancelEventHandler(Form_Closing);
			this.KeyDown+=new KeyEventHandler(Form_KeyDown);

			this.SetStyle( ControlStyles.AllPaintingInWmPaint |
							ControlStyles.UserPaint |
							ControlStyles.DoubleBuffer, true);

			objectList = new Dictionary<long,TuioObject>(128);
			cursorList = new Dictionary<long,TuioCursor>(128);
			blobList   = new Dictionary<long,TuioBlob>(128);
			
			client = new TuioClient(port);
			client.addTuioListener(this);

			client.connect();
            appleSound = new SoundPlayer("apple.wav");
            bananaSound = new SoundPlayer("banana01.wav");
            carSound = new SoundPlayer("car01.wav");
            dogSound = new SoundPlayer("dog01.wav");

            appleSound.Load();
            bananaSound.Load();
            carSound.Load();
            dogSound.Load();
        }

		private void Form_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e) {

 			if ( e.KeyData == Keys.F1) {
	 			if (fullscreen == false) {

					width = screen_width;
					height = screen_height;

					window_left = this.Left;
					window_top = this.Top;

					this.FormBorderStyle = FormBorderStyle.None;
		 			this.Left = 0;
		 			this.Top = 0;
		 			this.Width = screen_width;
		 			this.Height = screen_height;

		 			fullscreen = true;
	 			} else {

					width = window_width;
					height = window_height;

		 			this.FormBorderStyle = FormBorderStyle.Sizable;
		 			this.Left = window_left;
		 			this.Top = window_top;
		 			this.Width = window_width;
		 			this.Height = window_height;

		 			fullscreen = false;
	 			}
 			} else if ( e.KeyData == Keys.Escape) {
				this.Close();

 			} else if ( e.KeyData == Keys.V ) {
 				verbose=!verbose;
 			}

 		}

		private void Form_Closing(object sender, System.ComponentModel.CancelEventArgs e)
		{
			client.removeTuioListener(this);

			client.disconnect();
			System.Environment.Exit(0);
		}

		public void addTuioObject(TuioObject o) {
			lock(objectList) {
				objectList.Add(o.SessionID,o);
			} if (verbose) Console.WriteLine("add obj "+o.SymbolID+" ("+o.SessionID+") "+o.X+" "+o.Y+" "+o.Angle);
		}

		public void updateTuioObject(TuioObject o) {

			if (verbose) Console.WriteLine("set obj "+o.SymbolID+" "+o.SessionID+" "+o.X+" "+o.Y+" "+o.Angle+" "+o.MotionSpeed+" "+o.RotationSpeed+" "+o.MotionAccel+" "+o.RotationAccel);
		}

		public void removeTuioObject(TuioObject o) {
			lock(objectList) {
				objectList.Remove(o.SessionID);
			}
			if (verbose) Console.WriteLine("del obj "+o.SymbolID+" ("+o.SessionID+")");
		}

		public void addTuioCursor(TuioCursor c) {
			lock(cursorList) {
				cursorList.Add(c.SessionID,c);
			}
			if (verbose) Console.WriteLine("add cur "+c.CursorID + " ("+c.SessionID+") "+c.X+" "+c.Y);
		}

		public void updateTuioCursor(TuioCursor c) {
			if (verbose) Console.WriteLine("set cur "+c.CursorID + " ("+c.SessionID+") "+c.X+" "+c.Y+" "+c.MotionSpeed+" "+c.MotionAccel);
		}

		public void removeTuioCursor(TuioCursor c) {
			lock(cursorList) {
				cursorList.Remove(c.SessionID);
			}
			if (verbose) Console.WriteLine("del cur "+c.CursorID + " ("+c.SessionID+")");
 		}

    private void InitializeComponent()
    {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "TuioDemo";
            this.Load += new System.EventHandler(this.TuioDemo_Load);
            this.ResumeLayout(false);

    }

    private void TuioDemo_Load(object sender, EventArgs e)
    {

    }

    public void addTuioBlob(TuioBlob b) {
			lock(blobList) {
				blobList.Add(b.SessionID,b);
			}
			if (verbose) Console.WriteLine("add blb "+b.BlobID + " ("+b.SessionID+") "+b.X+" "+b.Y+" "+b.Angle+" "+b.Width+" "+b.Height+" "+b.Area);
		}

		public void updateTuioBlob(TuioBlob b) {
		
			if (verbose) Console.WriteLine("set blb "+b.BlobID + " ("+b.SessionID+") "+b.X+" "+b.Y+" "+b.Angle+" "+b.Width+" "+b.Height+" "+b.Area+" "+b.MotionSpeed+" "+b.RotationSpeed+" "+b.MotionAccel+" "+b.RotationAccel);
		}

		public void removeTuioBlob(TuioBlob b) {
			lock(blobList) {
				blobList.Remove(b.SessionID);
			}
			if (verbose) Console.WriteLine("del blb "+b.BlobID + " ("+b.SessionID+")");
		}

		public void refresh(TuioTime frameTime) {
			Invalidate();
		}

    private void DrawLoginScreen(Graphics g)
    {
        g.DrawImage(bgAlphabet, 0, 0, width, height);

        SolidBrush overlay = new SolidBrush(Color.FromArgb(180, 255, 255, 255));
        g.FillRectangle(overlay, 0, 0, width, height);

        g.DrawString("Learn Your ABC!",
            new Font("Comic Sans MS", 36, FontStyle.Bold),
            Brushes.DarkBlue,
            width / 2 - 200,
            40);

        g.DrawString("Fun Learning with Objects",
            new Font("Comic Sans MS", 18),
            Brushes.DarkGreen,
            width / 2 - 150,
            100);

        g.DrawImage(iconABC, width / 2 - 250, 150, 100, 100);
        g.DrawImage(iconApple, width / 2 + 150, 150, 100, 100);

        if (kidImage != null)
            g.DrawImage(kidImage, width / 2 - 80, 150, 150, 150);


        Rectangle signInBox = new Rectangle(width / 2 - 160, 320, 320, 70);
        Rectangle signUpBox = new Rectangle(width / 2 - 160, 410, 320, 70);

        SolidBrush btn1 = new SolidBrush(Color.FromArgb(100, 200, 255));
        g.FillRectangle(btn1, signInBox);
        g.DrawRectangle(new Pen(Color.DarkBlue, 3), signInBox);

        g.DrawString("Sign In",
            new Font("Comic Sans MS", 20, FontStyle.Bold),
            Brushes.White,
            signInBox.X + 100,
            signInBox.Y + 18);

        SolidBrush btn2 = new SolidBrush(Color.FromArgb(120, 255, 150));
        g.FillRectangle(btn2, signUpBox);
        g.DrawRectangle(new Pen(Color.DarkGreen, 3), signUpBox);

        g.DrawString("Sign Up",
            new Font("Comic Sans MS", 20, FontStyle.Bold),
            Brushes.White,
            signUpBox.X + 95,
            signUpBox.Y + 18);
    }

    private void DrawLearningScreen(Graphics g)
    {
        letterBox = new Rectangle(width / 2 - 180, height / 2 - 180, 350, 100);
        wordBox = new Rectangle(width / 2 - 180, height / 2 - 60, 350, 100);
        imageBox = new Rectangle(width / 2 - 180, height / 2 + 60, 350, 150);

        // draw background
        g.Clear(Color.White);
        Pen boxPen = new Pen(Color.White, 2);


        SolidBrush letterBrush = new SolidBrush(Color.LightSkyBlue);
        SolidBrush wordBrush = new SolidBrush(Color.LightGreen);
        SolidBrush imagBrush = new SolidBrush(Color.Orange);

        g.FillRectangle(letterBrush, letterBox);
        g.FillRectangle(wordBrush, wordBox);
        g.FillRectangle(imagBrush, imageBox);

         
        g.DrawRectangle(boxPen, letterBox);
        g.DrawRectangle(boxPen, wordBox);
        g.DrawRectangle(boxPen, imageBox);
        if (objectList.Count == 0)
        {
            isLearningMode = false;
        }
        if (objectList.Count > 0)
        {
            lock (objectList)
            {
                foreach (TuioObject tobj in objectList.Values)
                {
                    if (tobj.SymbolID == 0)
                    {
                        isLearningMode = true;
                    }
                    if (tobj.SymbolID == 1) // Apple marker
                    {
                        double angleDeg = tobj.Angle * 180 / Math.PI;

                        if (angleDeg < 0)
                            angleDeg += 360;
                        debugAngleText = "Angle: " + angleDeg.ToString("0.00");

                        if (angleDeg < 45)
                        {
                            letterText = "A";
                            wordText = "";

                        }

                        else if (angleDeg >= 45 && angleDeg < 135)
                        {
                            letterText = "A";
                            wordText = "Apple";

                            if (!appleLearned)
                            {
                                wordsUnlocked++;
                                appleLearned = true;
                            }
                        }

                        else if (angleDeg >= 225 && angleDeg <= 315)
                        {
                            letterText = "A";
                            wordText = "Apple";

                            if (!appleSoundPlayed)
                            {
                                appleSound.Play();
                                appleSoundPlayed = true;
                            }

                        }
                        else
                        {
                            appleSoundPlayed = false;
                        }
                    }
                    if (tobj.SymbolID == 2) // banana marker 
                    {
                        double angleDeg = tobj.Angle * 180 / Math.PI;

                        if (angleDeg < 0)
                            angleDeg += 360;
                        debugAngleText = "Angle: " + angleDeg.ToString("0.00");

                        if (angleDeg < 45)
                        {
                            letterText = "B";
                            wordText = "";

                        }

                        else if (angleDeg >= 45 && angleDeg < 135)
                        {
                            letterText = "B";
                            wordText = "Banana";

                            if (!bananaLearned)
                            {
                                wordsUnlocked++;
                                bananaLearned = true;
                            }
                        }

                        else if (angleDeg >= 225 && angleDeg <= 315)
                        {
                            letterText = "B";
                            wordText = "Banana";

                            if (!bananaSoundPlayed)
                            {
                                bananaSound.Play();
                                bananaSoundPlayed = true;
                            }

                        }
                        else
                        {
                            bananaSoundPlayed = false;
                        }
                    }
                    if (tobj.SymbolID == 3) // car marker 
                    {
                        double angleDeg = tobj.Angle * 180 / Math.PI;

                        if (angleDeg < 0)
                            angleDeg += 360;
                        debugAngleText = "Angle: " + angleDeg.ToString("0.00");

                        if (angleDeg < 45)
                        {
                            letterText = "C";
                            wordText = "";

                        }

                        else if (angleDeg >= 45 && angleDeg < 135)
                        {
                            letterText = "C";
                            wordText = "Car";

                            if (!carLearned)
                            {
                                wordsUnlocked++;
                                carLearned = true;
                            }
                        }

                        else if (angleDeg >= 225 && angleDeg <= 315)
                        {
                            letterText = "C";
                            wordText = "Car";
                            if (!carSoundPlayed)
                            {
                                carSound.Play();
                                carSoundPlayed = true;
                            }

                        }
                        else
                        {
                            carSoundPlayed = false;
                        }
                    }
                    if (tobj.SymbolID == 4) // Dog marker 
                    {
                        double angleDeg = tobj.Angle * 180 / Math.PI;

                        if (angleDeg < 0)
                            angleDeg += 360;
                        debugAngleText = "Angle: " + angleDeg.ToString("0.00");

                        if (angleDeg < 45)
                        {
                            letterText = "D";
                            wordText = "";

                        }

                        else if (angleDeg >= 45 && angleDeg < 135)
                        {
                            letterText = "D";
                            wordText = "Dog";

                            if (!dogLearned)
                            {
                                wordsUnlocked++;
                                dogLearned = true;
                            }
                        }

                        else if (angleDeg >= 225 && angleDeg <= 315)
                        {
                            letterText = "D";
                            wordText = "Dog";

                            if (!dogSoundPlayed)
                            {
                                dogSound.Play();
                                dogSoundPlayed = true;
                            }
                        }
                        else
                        {
                            dogSoundPlayed = false;
                        }
                    }
                }
            }
        }

        if (wordText == "Apple" && letterText == "A")
        {
            g.DrawString("Apple", new Font("Arial", 40, FontStyle.Bold),
                Brushes.DarkRed,
                wordBox.X + 100,
                wordBox.Y + 20);

            g.DrawImage(char1,
                imageBox.X + 90,
                imageBox.Y - 5,
                160,
                160);
        }
        if (letterText == "A")
        {
            g.DrawString("A", new Font("Arial", 60, FontStyle.Bold),
                Brushes.DarkBlue,
                letterBox.X + 150,
                letterBox.Y + 10);
        }
        if (wordText == "Banana" && letterText == "B")
        {
            g.DrawString("Banana", new Font("Arial", 40, FontStyle.Bold),
                Brushes.DarkRed,
                wordBox.X + 100,
                wordBox.Y + 20);

            g.DrawImage(char2,
                imageBox.X + 90,
                imageBox.Y - 5,
                160,
                160);
        }
        if (letterText == "B")
        {
            g.DrawString("B", new Font("Arial", 60, FontStyle.Bold),
                Brushes.DarkBlue,
                letterBox.X + 150,
                letterBox.Y + 10);
        }
        if (wordText == "Car" && letterText == "C")
        {
            g.DrawString("Car", new Font("Arial", 40, FontStyle.Bold),
                Brushes.DarkRed,
                wordBox.X + 100,
                wordBox.Y + 20);

            g.DrawImage(char3,
                imageBox.X + 90,
                imageBox.Y - 5,
                160,
                160);
        }
        if (letterText == "C")
        {
            g.DrawString("C", new Font("Arial", 60, FontStyle.Bold),
                Brushes.DarkBlue,
                letterBox.X + 150,
                letterBox.Y + 10);
        }
        if (wordText == "Dog" && letterText == "D")
        {
            g.DrawString("Dog", new Font("Arial", 40, FontStyle.Bold),
               Brushes.DarkRed,
               wordBox.X + 100,
               wordBox.Y + 20);

            g.DrawImage(char4,
                imageBox.X + 90,
                imageBox.Y - 5,
                160,
                160);
        }
        if (letterText == "D")
        {
            g.DrawString("D", new Font("Arial", 60, FontStyle.Bold),
                Brushes.DarkBlue,
                letterBox.X + 150,
                letterBox.Y + 10);
        }

        g.DrawString("Words Learned: " + wordsUnlocked + "/10",
            new Font("Arial", 18),
            Brushes.Black,
            width / 2 - 180,
            30);

        g.DrawString("Rotate the object to learn the word!",
            new Font("Arial", 18),
            Brushes.Red,
            width / 2 - 200,
            height - 30);
        g.DrawString(debugAngleText,
            new Font("Arial", 16),
            Brushes.Black,
            20,
            height - 50);
    }
    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;

        lock (objectList)
        {
            foreach (TuioObject tobj in objectList.Values)
            {
                if (tobj.SymbolID == 0)
                {
                    hasLoggedIn = true;
                }
            }
        }

        isLearningMode = hasLoggedIn;

        if (!isLearningMode)
        {
            DrawLoginScreen(g);
        }
        else
        {
            DrawLearningScreen(g);
        }
    }

    public static void Main(String[] argv) {
	 		int port = 0;
			switch (argv.Length) {
				case 1:
					port = int.Parse(argv[0],null);
					if(port==0) goto default;
					break;
				case 0:
					port = 3333;
					break;
				default:
					Console.WriteLine("usage: mono TuioDemo [port]");
					System.Environment.Exit(0);
					break;
			}
			
			TuioDemo app = new TuioDemo(port);
			Application.Run(app);
		}
	}
