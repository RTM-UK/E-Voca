using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace EdwardsVoca
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new VocaForm());
        }
    }

    internal sealed class VocaForm : Form
    {
        private readonly SapiSpeaker speaker;
        private TextBox sentenceBox;
        private Label statusLabel;
        private string sentenceText;

        public VocaForm()
        {
            speaker = new SapiSpeaker();
            sentenceText = string.Empty;

            Text = "Edwards Voca";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1050, 700);
            Size = new Size(1260, 820);
            BackColor = Color.FromArgb(8, 13, 25);
            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);

            FuturisticHeader header = new FuturisticHeader();
            header.Dock = DockStyle.Top;
            header.Height = 86;
            header.Padding = new Padding(28, 12, 28, 12);
            header.BackColor = Color.FromArgb(11, 18, 32);
            Controls.Add(header);

            Label title = new Label();
            title.Text = "Edwards Voca";
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.Font = new Font("Segoe UI Semibold", 27F, FontStyle.Bold, GraphicsUnit.Point);
            title.ForeColor = Color.FromArgb(236, 252, 255);
            header.Controls.Add(title);

            Label voiceLabel = new Label();
            voiceLabel.Text = "Voice target: male, age 17";
            voiceLabel.Dock = DockStyle.Right;
            voiceLabel.Width = 260;
            voiceLabel.TextAlign = ContentAlignment.MiddleRight;
            voiceLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            voiceLabel.ForeColor = Color.FromArgb(120, 226, 255);
            header.Controls.Add(voiceLabel);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(18, 20, 18, 18);
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(root);

            root.Controls.Add(CreateCenterPanel(), 0, 0);
            root.Controls.Add(CreatePhraseTabs(), 0, 1);
        }

        private Control CreateCenterPanel()
        {
            ModernPanel panel = new ModernPanel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(18);
            panel.BackColor = Color.FromArgb(13, 22, 39);
            panel.BorderColor = Color.FromArgb(38, 236, 255);
            panel.GlowColor = Color.FromArgb(34, 93, 122);
            panel.Radius = 20;

            Label heading = new Label();
            heading.Text = "Sentence - click the box to speak it";
            heading.Dock = DockStyle.Top;
            heading.Height = 40;
            heading.TextAlign = ContentAlignment.MiddleLeft;
            heading.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point);
            heading.ForeColor = Color.FromArgb(220, 248, 255);
            panel.Controls.Add(heading);

            Panel sentenceFrame = new Panel();
            sentenceFrame.Dock = DockStyle.Fill;
            sentenceFrame.Padding = new Padding(12);
            sentenceFrame.BackColor = Color.FromArgb(7, 12, 22);
            panel.Controls.Add(sentenceFrame);
            sentenceFrame.BringToFront();

            sentenceBox = new TextBox();
            sentenceBox.Multiline = true;
            sentenceBox.ReadOnly = true;
            sentenceBox.Dock = DockStyle.Fill;
            sentenceBox.BackColor = Color.FromArgb(7, 12, 22);
            sentenceBox.ForeColor = Color.FromArgb(232, 253, 255);
            sentenceBox.BorderStyle = BorderStyle.None;
            sentenceBox.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            sentenceBox.TextAlign = HorizontalAlignment.Center;
            sentenceBox.Cursor = Cursors.Hand;
            sentenceBox.Click += delegate { SpeakSentence(); };
            sentenceFrame.Controls.Add(sentenceBox);

            TableLayoutPanel actions = new TableLayoutPanel();
            actions.Dock = DockStyle.Bottom;
            actions.Height = 86;
            actions.ColumnCount = 4;
            actions.RowCount = 1;
            actions.Padding = new Padding(0, 12, 0, 0);
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panel.Controls.Add(actions);

            Button speak = CreateActionButton("Speak sentence");
            speak.Click += delegate { SpeakSentence(); };
            actions.Controls.Add(speak, 0, 0);

            Button space = CreateActionButton("Space");
            space.BackColor = Color.FromArgb(78, 91, 232);
            ((ModernButton)space).AccentColor = Color.FromArgb(78, 91, 232);
            space.Click += delegate { AddSpace(); };
            actions.Controls.Add(space, 1, 0);

            Button delete = CreateActionButton("Delete");
            delete.BackColor = Color.FromArgb(229, 105, 49);
            ((ModernButton)delete).AccentColor = Color.FromArgb(229, 105, 49);
            delete.Click += delegate { DeleteLast(); };
            actions.Controls.Add(delete, 2, 0);

            Button clear = CreateActionButton("Clear");
            clear.BackColor = Color.FromArgb(91, 107, 128);
            ((ModernButton)clear).AccentColor = Color.FromArgb(91, 107, 128);
            clear.Click += delegate { ClearSentence(); };
            actions.Controls.Add(clear, 3, 0);

            statusLabel = new Label();
            statusLabel.Text = "Hold a phrase for 2 seconds to add and speak it.";
            statusLabel.Dock = DockStyle.Bottom;
            statusLabel.Height = 38;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            statusLabel.ForeColor = Color.FromArgb(146, 177, 198);
            statusLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            panel.Controls.Add(statusLabel);

            return panel;
        }

        private Control CreatePhraseTabs()
        {
            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            tabs.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
            tabs.Appearance = TabAppearance.FlatButtons;
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.ItemSize = new Size(96, 38);
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.BackColor = Color.FromArgb(8, 13, 25);
            tabs.DrawItem += DrawTab;

            AddTab(tabs, "Common", new string[]
            {
                "Hi", "Hello", "Yes", "No", "Please", "Thank you", "Sorry", "Okay",
                "I need help", "I do not understand", "Can you repeat that", "Wait please",
                "I want this", "I do not want that", "I like it", "I do not like it",
                "Good morning", "Good night", "How are you", "I am ready",
                "I need a break", "Stop", "Go", "Come here"
            }, Color.FromArgb(74, 100, 255));

            AddTab(tabs, "Needs", new string[]
            {
                "Water please", "Food please", "Bathroom", "Toilet", "Help me",
                "I am cold", "I am hot", "I am tired", "I need medicine", "I feel sick",
                "Pain", "I need my phone", "I need my glasses", "I need my chair",
                "I need to lie down", "I need to sit up", "I need privacy", "I need quiet",
                "Turn the light on", "Turn the light off", "Open the window", "Close the door",
                "Call someone", "Emergency"
            }, Color.FromArgb(0, 177, 201));

            AddTab(tabs, "Food", new string[]
            {
                "Breakfast", "Lunch", "Dinner", "Snack", "Sandwich", "Toast",
                "Cereal", "Soup", "Rice", "Pasta", "Chicken", "Fish",
                "Egg", "Cheese", "Yoghurt", "Fruit", "Apple", "Banana",
                "Vegetables", "Crisps", "Biscuit", "Cake", "Chocolate", "Ice cream"
            }, Color.FromArgb(0, 184, 132));

            AddTab(tabs, "Drinks", new string[]
            {
                "Water", "Tea", "Coffee", "Juice", "Milk", "Hot chocolate",
                "Lemonade", "Cola", "No ice", "With ice", "Straw please", "Cup please",
                "Bottle please", "More drink", "Finished drink", "Too hot",
                "Too cold", "Sugar", "No sugar", "Thirsty", "Sip please", "Drink slowly"
            }, Color.FromArgb(0, 146, 214));

            AddTab(tabs, "Feelings", new string[]
            {
                "I am happy", "I am sad", "I am angry", "I am scared", "I am worried",
                "I am excited", "I am bored", "I am lonely", "I am calm", "I am confused",
                "I am uncomfortable", "I am okay", "I feel better", "I feel worse",
                "I am tired", "I cannot sleep", "I need comfort", "I need space",
                "That hurts my feelings", "I love you", "I miss you", "I am proud"
            }, Color.FromArgb(230, 100, 52));

            AddTab(tabs, "Health", new string[]
            {
                "My head hurts", "My stomach hurts", "My chest hurts", "My throat hurts",
                "My arm hurts", "My leg hurts", "My back hurts", "I feel dizzy",
                "I feel sick", "I might be sick", "I cannot breathe well", "I need a doctor",
                "I need a nurse", "I need pain relief", "I need my inhaler", "I need a tissue",
                "It is itchy", "It is too tight", "Move me carefully", "Check my temperature",
                "I need rest", "Call emergency services"
            }, Color.FromArgb(225, 68, 112));

            AddTab(tabs, "People", new string[]
            {
                "Mum", "Dad", "Brother", "Sister", "Friend", "Carer",
                "Doctor", "Nurse", "Teacher", "Support worker", "Grandma", "Grandad",
                "Auntie", "Uncle", "Cousin", "Neighbour", "Manager", "Reception",
                "I want to see", "Please tell", "Please call", "Where is"
            }, Color.FromArgb(135, 84, 255));

            AddTab(tabs, "Places", new string[]
            {
                "Home", "Bedroom", "Bathroom", "Kitchen", "Garden", "Car",
                "School", "College", "Work", "Shop", "Hospital", "Doctor surgery",
                "Park", "Cafe", "Restaurant", "Bus stop", "Train station", "Outside",
                "Inside", "Upstairs", "Downstairs", "Here", "There", "I want to go"
            }, Color.FromArgb(82, 180, 92));

            AddTab(tabs, "Actions", new string[]
            {
                "Look", "Listen", "Read", "Write", "Open", "Close",
                "Start", "Stop", "Move", "Turn", "Lift", "Lower",
                "Wash", "Brush teeth", "Get dressed", "Change clothes", "Charge it", "Plug it in",
                "Turn up volume", "Turn down volume", "Slow down", "Hurry up", "Try again", "Finished"
            }, Color.FromArgb(108, 122, 146));

            AddTab(tabs, "Questions", new string[]
            {
                "Who", "What", "Where", "When", "Why", "How",
                "Can I", "Can you", "Do you", "Is it", "Are we", "Will you",
                "What time is it", "What is happening", "Where are we going", "When will it happen",
                "Can I have that", "Can I go there", "Can you help me", "Can you explain",
                "Why not", "How long", "Which one", "What next"
            }, Color.FromArgb(194, 120, 70));

            AddTab(tabs, "Letters", new string[]
            {
                "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
                "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"
            }, Color.FromArgb(38, 144, 255));

            AddTab(tabs, "Numbers", new string[]
            {
                "0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
                "10", "20", "30", "40", "50", "100", "First", "Second",
                "One more", "More", "Less", "All", "None", "Half"
            }, Color.FromArgb(240, 145, 43));

            AddTab(tabs, "Time", new string[]
            {
                "Now", "Later", "Soon", "Today", "Tomorrow", "Yesterday",
                "Morning", "Afternoon", "Evening", "Night", "Before", "After",
                "In a minute", "In five minutes", "In ten minutes", "At lunchtime",
                "At bedtime", "Early", "Late", "Again", "Never", "Always"
            }, Color.FromArgb(72, 181, 190));

            return tabs;
        }

        private void AddTab(TabControl tabs, string name, string[] phrases, Color accent)
        {
            TabPage page = new TabPage(name);
            page.BackColor = Color.FromArgb(8, 13, 25);
            page.Padding = new Padding(8, 14, 8, 8);
            page.Controls.Add(CreateArea(name, phrases, accent));
            tabs.TabPages.Add(page);
        }

        private void DrawTab(object sender, DrawItemEventArgs e)
        {
            TabControl tabs = sender as TabControl;
            if (tabs == null)
            {
                return;
            }

            bool selected = e.Index == tabs.SelectedIndex;
            Rectangle bounds = e.Bounds;
            bounds.Inflate(-3, -5);

            using (GraphicsPath path = RoundedRect(bounds, 12))
            using (Brush fill = new LinearGradientBrush(bounds, selected ? Color.FromArgb(25, 204, 255) : Color.FromArgb(18, 29, 48), selected ? Color.FromArgb(104, 80, 255) : Color.FromArgb(11, 18, 32), LinearGradientMode.Horizontal))
            using (Pen border = new Pen(selected ? Color.FromArgb(122, 238, 255) : Color.FromArgb(43, 59, 82)))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                tabs.TabPages[e.Index].Text,
                tabs.Font,
                bounds,
                selected ? Color.White : Color.FromArgb(186, 211, 232),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private Control CreateArea(string heading, string[] phrases, Color accent)
        {
            ModernPanel wrapper = new ModernPanel();
            wrapper.Dock = DockStyle.Fill;
            wrapper.Padding = new Padding(16);
            wrapper.BackColor = Color.FromArgb(12, 20, 36);
            wrapper.BorderColor = Color.FromArgb(50, 228, 255);
            wrapper.GlowColor = Color.FromArgb(28, 74, 109);
            wrapper.Radius = 18;

            Label label = new Label();
            label.Text = heading;
            label.Dock = DockStyle.Top;
            label.Height = 38;
            label.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point);
            label.ForeColor = Color.FromArgb(225, 250, 255);
            label.TextAlign = ContentAlignment.MiddleLeft;
            wrapper.Controls.Add(label);

            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.ColumnCount = 4;
            grid.RowCount = (int)Math.Ceiling(phrases.Length / 4D);
            grid.Padding = new Padding(0, 4, 0, 0);
            for (int i = 0; i < 4; i++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            for (int i = 0; i < grid.RowCount; i++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / grid.RowCount));
            }

            for (int i = 0; i < phrases.Length; i++)
            {
                HoldButton button = new HoldButton();
                button.Text = phrases[i];
                button.Dock = DockStyle.Fill;
                button.Margin = new Padding(5);
                button.BackColor = accent;
                button.AccentColor = accent;
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
                button.HoldCompleted += delegate(object sender, EventArgs e)
                {
                    HoldButton held = sender as HoldButton;
                    if (held != null)
                    {
                        AddAndSpeak(held.Text);
                    }
                };
                grid.Controls.Add(button, i % 4, i / 4);
            }

            wrapper.Controls.Add(grid);
            grid.BringToFront();
            return wrapper;
        }

        private Button CreateActionButton(string text)
        {
            ModernButton button = new ModernButton();
            button.Text = text;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(6);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(16, 184, 139);
            ((ModernButton)button).AccentColor = Color.FromArgb(16, 184, 139);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point);
            return button;
        }

        private void AddAndSpeak(string phrase)
        {
            AppendToSentence(phrase);
            statusLabel.Text = "Added: " + phrase;
            Speak(phrase);
        }

        private void AppendToSentence(string text)
        {
            bool isSingleLetterOrNumber = text.Length == 1 && char.IsLetterOrDigit(text[0]);
            bool previousIsLetterOrNumber = sentenceText.Length > 0 && char.IsLetterOrDigit(sentenceText[sentenceText.Length - 1]);

            if (sentenceText.Length == 0)
            {
                sentenceText = text;
            }
            else if (isSingleLetterOrNumber && previousIsLetterOrNumber)
            {
                sentenceText += text;
            }
            else
            {
                if (!sentenceText.EndsWith(" "))
                {
                    sentenceText += " ";
                }

                sentenceText += text;
            }

            sentenceBox.Text = sentenceText;
        }

        private void AddSpace()
        {
            if (sentenceText.Length > 0 && !sentenceText.EndsWith(" "))
            {
                sentenceText += " ";
                sentenceBox.Text = sentenceText;
                statusLabel.Text = "Added a space.";
            }
        }

        private void DeleteLast()
        {
            if (sentenceText.Length == 0)
            {
                statusLabel.Text = "Nothing to delete.";
                return;
            }

            sentenceText = sentenceText.Substring(0, sentenceText.Length - 1);
            sentenceBox.Text = sentenceText;
            statusLabel.Text = "Deleted last character.";
        }

        private void SpeakSentence()
        {
            string sentence = sentenceBox.Text.Trim();
            if (sentence.Length == 0)
            {
                statusLabel.Text = "No sentence yet.";
                return;
            }

            statusLabel.Text = "Speaking sentence.";
            Speak(sentence);
        }

        private void ClearSentence()
        {
            sentenceText = string.Empty;
            sentenceBox.Clear();
            statusLabel.Text = "Sentence cleared.";
        }

        private void Speak(string text)
        {
            try
            {
                speaker.SpeakAsync(text);
            }
            catch
            {
                statusLabel.Text = "Speech is unavailable on this computer.";
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
        }

        internal static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal class ModernPanel : Panel
    {
        public int Radius { get; set; }
        public Color BorderColor { get; set; }
        public Color GlowColor { get; set; }

        public ModernPanel()
        {
            Radius = 16;
            BorderColor = Color.FromArgb(218, 225, 235);
            GlowColor = Color.FromArgb(36, 53, 78);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle bounds = ClientRectangle;
            bounds.Width -= 1;
            bounds.Height -= 1;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent == null ? Color.FromArgb(8, 13, 25) : Parent.BackColor);

            Rectangle glowBounds = bounds;
            glowBounds.Inflate(-2, -2);
            using (GraphicsPath glowPath = VocaForm.RoundedRect(glowBounds, Radius))
            using (Pen glow = new Pen(Color.FromArgb(130, GlowColor), 4F))
            {
                e.Graphics.DrawPath(glow, glowPath);
            }

            bounds.Inflate(-3, -3);
            using (GraphicsPath path = VocaForm.RoundedRect(bounds, Radius))
            using (SolidBrush fill = new SolidBrush(BackColor))
            using (Pen border = new Pen(BorderColor))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
            }
        }
    }

    internal sealed class FuturisticHeader : Panel
    {
        public FuturisticHeader()
        {
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(9, 15, 28), Color.FromArgb(20, 31, 55), LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }

            using (Pen line = new Pen(Color.FromArgb(96, 226, 255), 2F))
            {
                e.Graphics.DrawLine(line, 0, Height - 2, Width, Height - 2);
            }

            using (Pen faint = new Pen(Color.FromArgb(28, 92, 130), 1F))
            {
                for (int x = 28; x < Width; x += 72)
                {
                    e.Graphics.DrawLine(faint, x, Height - 18, x + 34, Height - 18);
                }
            }
        }
    }

    internal class ModernButton : Button
    {
        public Color AccentColor { get; set; }

        public ModernButton()
        {
            AccentColor = Color.FromArgb(30, 124, 91);
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width > 0 && Height > 0)
            {
                Region oldRegion = Region;
                using (GraphicsPath path = VocaForm.RoundedRect(new Rectangle(0, 0, Width, Height), 15))
                {
                    Region = new Region(path);
                }

                if (oldRegion != null)
                {
                    oldRegion.Dispose();
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = ClientRectangle;
            bounds.Inflate(-1, -1);
            e.Graphics.Clear(Parent == null ? Color.FromArgb(8, 13, 25) : Parent.BackColor);

            Color fillColor = Enabled ? AccentColor : Color.FromArgb(156, 163, 175);
            if (ClientRectangle.Contains(PointToClient(Cursor.Position)) && MouseButtons != MouseButtons.Left)
            {
                fillColor = ControlPaint.Light(fillColor, 0.12F);
            }

            using (GraphicsPath path = VocaForm.RoundedRect(bounds, 14))
            using (LinearGradientBrush fill = new LinearGradientBrush(bounds, ControlPaint.Light(fillColor, 0.18F), ControlPaint.Dark(fillColor, 0.18F), LinearGradientMode.ForwardDiagonal))
            using (Pen glow = new Pen(Color.FromArgb(135, 93, 232, 255), 1.4F))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(glow, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }

    internal sealed class SapiSpeaker
    {
        private readonly object voice;
        private const int AsyncAndXmlFlags = 9;

        public SapiSpeaker()
        {
            Type voiceType = Type.GetTypeFromProgID("SAPI.SpVoice");
            if (voiceType != null)
            {
                voice = Activator.CreateInstance(voiceType);
                ChooseTeenBoyStyleVoice();
                SetVoiceSetting("Rate", 2);
                SetVoiceSetting("Volume", 100);
            }
        }

        public bool IsAvailable
        {
            get { return voice != null; }
        }

        public void SpeakAsync(string text)
        {
            if (voice == null)
            {
                throw new InvalidOperationException("SAPI speech is not available.");
            }

            string xml = "<pitch middle='8'><rate speed='2'>" + EscapeXml(text) + "</rate></pitch>";
            voice.GetType().InvokeMember(
                "Speak",
                BindingFlags.InvokeMethod,
                null,
                voice,
                new object[] { xml, AsyncAndXmlFlags });
        }

        private void ChooseTeenBoyStyleVoice()
        {
            try
            {
                object voices = voice.GetType().InvokeMember("GetVoices", BindingFlags.InvokeMethod, null, voice, null);
                int count = (int)voices.GetType().InvokeMember("Count", BindingFlags.GetProperty, null, voices, null);
                object best = null;
                int bestScore = -1;

                for (int i = 0; i < count; i++)
                {
                    object token = voices.GetType().InvokeMember("Item", BindingFlags.InvokeMethod, null, voices, new object[] { i });
                    string description = Convert.ToString(token.GetType().InvokeMember("GetDescription", BindingFlags.InvokeMethod, null, token, null)).ToLowerInvariant();
                    int score = VoiceScore(description);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = token;
                    }
                }

                if (best != null && bestScore > 0)
                {
                    voice.GetType().InvokeMember("Voice", BindingFlags.SetProperty, null, voice, new object[] { best });
                }
            }
            catch
            {
            }
        }

        private static int VoiceScore(string description)
        {
            int score = 0;
            if (description.Contains("david")) score += 100;
            if (description.Contains("george")) score += 95;
            if (description.Contains("ryan")) score += 90;
            if (description.Contains("guy")) score += 88;
            if (description.Contains("mark")) score += 80;
            if (description.Contains("james")) score += 75;
            if (description.Contains("daniel")) score += 72;
            if (description.Contains("teen") || description.Contains("young") || description.Contains("boy")) score += 70;
            if (description.Contains("male")) score += 60;
            if (description.Contains("english") || description.Contains("united kingdom") || description.Contains("great britain")) score += 15;
            if (description.Contains("hazel") || description.Contains("zira") || description.Contains("female")) score -= 40;
            return score;
        }

        private void SetVoiceSetting(string propertyName, object value)
        {
            try
            {
                voice.GetType().InvokeMember(propertyName, BindingFlags.SetProperty, null, voice, new object[] { value });
            }
            catch
            {
            }
        }

        private static string EscapeXml(string text)
        {
            return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
        }
    }

    internal sealed class HoldButton : ModernButton
    {
        private readonly Timer timer;
        private DateTime startedAt;
        private bool holding;
        private float progress;

        public event EventHandler HoldCompleted;

        public HoldButton()
        {
            timer = new Timer();
            timer.Interval = 35;
            timer.Tick += OnTimerTick;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                holding = true;
                progress = 0F;
                startedAt = DateTime.Now;
                timer.Start();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            CancelHold();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            CancelHold();
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (!holding)
            {
                return;
            }

            double elapsed = (DateTime.Now - startedAt).TotalMilliseconds;
            progress = (float)Math.Min(1D, elapsed / 2000D);
            Invalidate();

            if (progress >= 1F)
            {
                holding = false;
                timer.Stop();
                progress = 0F;
                Invalidate();

                EventHandler completed = HoldCompleted;
                if (completed != null)
                {
                    completed(this, EventArgs.Empty);
                }
            }
        }

        private void CancelHold()
        {
            if (!holding)
            {
                return;
            }

            holding = false;
            timer.Stop();
            progress = 0F;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            if (progress > 0F)
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(80, Color.White)))
                {
                    int width = (int)(ClientSize.Width * progress);
                    pevent.Graphics.FillRectangle(brush, 0, 0, width, ClientSize.Height);
                }

                TextRenderer.DrawText(
                    pevent.Graphics,
                    Text,
                    Font,
                    ClientRectangle,
                    ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            }
        }
    }
}
