namespace Music_Player
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxPlaylist = new ListBox();
            buttonAdd = new Button();
            buttonRemove = new Button();
            buttonClear = new Button();
            labelSearch = new Label();
            textBoxSearch = new TextBox();
            buttonClearSearch = new Button();
            buttonSavePlaylist = new Button();
            buttonLoadPlaylist = new Button();
            buttonMiniMode = new Button();
            labelTheme = new Label();
            comboBoxTheme = new ComboBox();
            buttonPrevious = new Button();
            buttonPlay = new Button();
            buttonPause = new Button();
            buttonStop = new Button();
            buttonNext = new Button();
            trackBarPosition = new TrackBar();
            labelCurrentTime = new Label();
            labelTotalTime = new Label();
            trackBarVolume = new TrackBar();
            labelVolume = new Label();
            checkBoxShuffle = new CheckBox();
            comboBoxRepeat = new ComboBox();
            labelRepeat = new Label();
            ((System.ComponentModel.ISupportInitialize)trackBarPosition).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).BeginInit();
            SuspendLayout();
            // 
            // listBoxPlaylist
            // 
            listBoxPlaylist.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBoxPlaylist.FormattingEnabled = true;
            listBoxPlaylist.Location = new Point(12, 41);
            listBoxPlaylist.Name = "listBoxPlaylist";
            listBoxPlaylist.Size = new Size(650, 229);
            listBoxPlaylist.TabIndex = 0;
            listBoxPlaylist.DoubleClick += listBoxPlaylist_DoubleClick;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAdd.Location = new Point(680, 12);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(96, 30);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonRemove
            // 
            buttonRemove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonRemove.Location = new Point(680, 48);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(96, 30);
            buttonRemove.TabIndex = 2;
            buttonRemove.Text = "Remove";
            buttonRemove.UseVisualStyleBackColor = true;
            buttonRemove.Click += buttonRemove_Click;
            // 
            // buttonClear
            // 
            buttonClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClear.Location = new Point(680, 84);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(96, 30);
            buttonClear.TabIndex = 3;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(12, 16);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(42, 15);
            labelSearch.TabIndex = 19;
            labelSearch.Text = "Search";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearch.Location = new Point(60, 12);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(544, 23);
            textBoxSearch.TabIndex = 20;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // buttonClearSearch
            // 
            buttonClearSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClearSearch.Location = new Point(610, 11);
            buttonClearSearch.Name = "buttonClearSearch";
            buttonClearSearch.Size = new Size(52, 25);
            buttonClearSearch.TabIndex = 21;
            buttonClearSearch.Text = "Clear";
            buttonClearSearch.UseVisualStyleBackColor = true;
            buttonClearSearch.Click += buttonClearSearch_Click;
            // 
            // buttonSavePlaylist
            // 
            buttonSavePlaylist.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSavePlaylist.Location = new Point(680, 120);
            buttonSavePlaylist.Name = "buttonSavePlaylist";
            buttonSavePlaylist.Size = new Size(96, 30);
            buttonSavePlaylist.TabIndex = 17;
            buttonSavePlaylist.Text = "Save List";
            buttonSavePlaylist.UseVisualStyleBackColor = true;
            buttonSavePlaylist.Click += buttonSavePlaylist_Click;
            // 
            // buttonLoadPlaylist
            // 
            buttonLoadPlaylist.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonLoadPlaylist.Location = new Point(680, 156);
            buttonLoadPlaylist.Name = "buttonLoadPlaylist";
            buttonLoadPlaylist.Size = new Size(96, 30);
            buttonLoadPlaylist.TabIndex = 18;
            buttonLoadPlaylist.Text = "Load List";
            buttonLoadPlaylist.UseVisualStyleBackColor = true;
            buttonLoadPlaylist.Click += buttonLoadPlaylist_Click;
            // 
            // buttonMiniMode
            // 
            buttonMiniMode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonMiniMode.Location = new Point(680, 192);
            buttonMiniMode.Name = "buttonMiniMode";
            buttonMiniMode.Size = new Size(96, 30);
            buttonMiniMode.TabIndex = 22;
            buttonMiniMode.Text = "Mini Mode";
            buttonMiniMode.UseVisualStyleBackColor = true;
            buttonMiniMode.Click += buttonMiniMode_Click;
            // 
            // labelTheme
            // 
            labelTheme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelTheme.AutoSize = true;
            labelTheme.Location = new Point(680, 229);
            labelTheme.Name = "labelTheme";
            labelTheme.Size = new Size(43, 15);
            labelTheme.TabIndex = 23;
            labelTheme.Text = "Theme";
            // 
            // comboBoxTheme
            // 
            comboBoxTheme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBoxTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTheme.FormattingEnabled = true;
            comboBoxTheme.Items.AddRange(new object[] { "Light", "Dark" });
            comboBoxTheme.Location = new Point(680, 247);
            comboBoxTheme.Name = "comboBoxTheme";
            comboBoxTheme.Size = new Size(96, 23);
            comboBoxTheme.TabIndex = 24;
            comboBoxTheme.SelectedIndexChanged += comboBoxTheme_SelectedIndexChanged;
            // 
            // buttonPrevious
            // 
            buttonPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonPrevious.Location = new Point(12, 321);
            buttonPrevious.Name = "buttonPrevious";
            buttonPrevious.Size = new Size(96, 34);
            buttonPrevious.TabIndex = 4;
            buttonPrevious.Text = "Previous";
            buttonPrevious.UseVisualStyleBackColor = true;
            buttonPrevious.Click += buttonPrevious_Click;
            // 
            // buttonPlay
            // 
            buttonPlay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonPlay.Location = new Point(114, 321);
            buttonPlay.Name = "buttonPlay";
            buttonPlay.Size = new Size(96, 34);
            buttonPlay.TabIndex = 5;
            buttonPlay.Text = "Play";
            buttonPlay.UseVisualStyleBackColor = true;
            buttonPlay.Click += buttonPlay_Click;
            // 
            // buttonPause
            // 
            buttonPause.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonPause.Location = new Point(216, 321);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new Size(96, 34);
            buttonPause.TabIndex = 6;
            buttonPause.Text = "Pause";
            buttonPause.UseVisualStyleBackColor = true;
            buttonPause.Click += buttonPause_Click;
            // 
            // buttonStop
            // 
            buttonStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonStop.Location = new Point(318, 321);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(96, 34);
            buttonStop.TabIndex = 7;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonNext
            // 
            buttonNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonNext.Location = new Point(420, 321);
            buttonNext.Name = "buttonNext";
            buttonNext.Size = new Size(96, 34);
            buttonNext.TabIndex = 8;
            buttonNext.Text = "Next";
            buttonNext.UseVisualStyleBackColor = true;
            buttonNext.Click += buttonNext_Click;
            // 
            // trackBarPosition
            // 
            trackBarPosition.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            trackBarPosition.Location = new Point(12, 277);
            trackBarPosition.Maximum = 100;
            trackBarPosition.Name = "trackBarPosition";
            trackBarPosition.Size = new Size(764, 45);
            trackBarPosition.TabIndex = 9;
            trackBarPosition.Scroll += trackBarPosition_Scroll;
            // 
            // labelCurrentTime
            // 
            labelCurrentTime.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelCurrentTime.AutoSize = true;
            labelCurrentTime.Location = new Point(12, 304);
            labelCurrentTime.Name = "labelCurrentTime";
            labelCurrentTime.Size = new Size(28, 15);
            labelCurrentTime.TabIndex = 10;
            labelCurrentTime.Text = "0:00";
            // 
            // labelTotalTime
            // 
            labelTotalTime.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelTotalTime.AutoSize = true;
            labelTotalTime.Location = new Point(742, 304);
            labelTotalTime.Name = "labelTotalTime";
            labelTotalTime.Size = new Size(28, 15);
            labelTotalTime.TabIndex = 11;
            labelTotalTime.Text = "0:00";
            // 
            // trackBarVolume
            // 
            trackBarVolume.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            trackBarVolume.Location = new Point(606, 321);
            trackBarVolume.Maximum = 100;
            trackBarVolume.Name = "trackBarVolume";
            trackBarVolume.Size = new Size(170, 45);
            trackBarVolume.TabIndex = 12;
            trackBarVolume.TickFrequency = 10;
            trackBarVolume.Value = 70;
            trackBarVolume.Scroll += trackBarVolume_Scroll;
            // 
            // labelVolume
            // 
            labelVolume.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelVolume.AutoSize = true;
            labelVolume.Location = new Point(548, 329);
            labelVolume.Name = "labelVolume";
            labelVolume.Size = new Size(47, 15);
            labelVolume.TabIndex = 13;
            labelVolume.Text = "Volume";
            // 
            // checkBoxShuffle
            // 
            checkBoxShuffle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            checkBoxShuffle.AutoSize = true;
            checkBoxShuffle.Location = new Point(12, 357);
            checkBoxShuffle.Name = "checkBoxShuffle";
            checkBoxShuffle.Size = new Size(63, 19);
            checkBoxShuffle.TabIndex = 14;
            checkBoxShuffle.Text = "Shuffle";
            checkBoxShuffle.UseVisualStyleBackColor = true;
            // 
            // comboBoxRepeat
            // 
            comboBoxRepeat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBoxRepeat.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRepeat.FormattingEnabled = true;
            comboBoxRepeat.Items.AddRange(new object[] { "Off", "One", "All" });
            comboBoxRepeat.Location = new Point(152, 354);
            comboBoxRepeat.Name = "comboBoxRepeat";
            comboBoxRepeat.Size = new Size(121, 23);
            comboBoxRepeat.TabIndex = 15;
            comboBoxRepeat.SelectedIndexChanged += comboBoxRepeat_SelectedIndexChanged;
            // 
            // labelRepeat
            // 
            labelRepeat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelRepeat.AutoSize = true;
            labelRepeat.Location = new Point(96, 357);
            labelRepeat.Name = "labelRepeat";
            labelRepeat.Size = new Size(43, 15);
            labelRepeat.TabIndex = 16;
            labelRepeat.Text = "Repeat";
            // 
            // Form1
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 385);
            Controls.Add(comboBoxTheme);
            Controls.Add(labelTheme);
            Controls.Add(buttonMiniMode);
            Controls.Add(buttonClearSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(labelSearch);
            Controls.Add(buttonLoadPlaylist);
            Controls.Add(buttonSavePlaylist);
            Controls.Add(labelRepeat);
            Controls.Add(comboBoxRepeat);
            Controls.Add(checkBoxShuffle);
            Controls.Add(labelVolume);
            Controls.Add(trackBarVolume);
            Controls.Add(labelTotalTime);
            Controls.Add(labelCurrentTime);
            Controls.Add(trackBarPosition);
            Controls.Add(buttonNext);
            Controls.Add(buttonStop);
            Controls.Add(buttonPause);
            Controls.Add(buttonPlay);
            Controls.Add(buttonPrevious);
            Controls.Add(buttonClear);
            Controls.Add(buttonRemove);
            Controls.Add(buttonAdd);
            Controls.Add(listBoxPlaylist);
            MinimumSize = new Size(804, 405);
            Name = "Form1";
            Text = "Music Player";
            Load += Form1_Load;
            DragDrop += Form1_DragDrop;
            DragEnter += Form1_DragEnter;
            ((System.ComponentModel.ISupportInitialize)trackBarPosition).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxPlaylist;
        private Button buttonAdd;
        private Button buttonRemove;
        private Button buttonClear;
        private Label labelSearch;
        private TextBox textBoxSearch;
        private Button buttonClearSearch;
        private Button buttonSavePlaylist;
        private Button buttonLoadPlaylist;
        private Button buttonMiniMode;
        private Label labelTheme;
        private ComboBox comboBoxTheme;
        private Button buttonPrevious;
        private Button buttonPlay;
        private Button buttonPause;
        private Button buttonStop;
        private Button buttonNext;
        private TrackBar trackBarPosition;
        private Label labelCurrentTime;
        private Label labelTotalTime;
        private TrackBar trackBarVolume;
        private Label labelVolume;
        private CheckBox checkBoxShuffle;
        private ComboBox comboBoxRepeat;
        private Label labelRepeat;
    }
}
