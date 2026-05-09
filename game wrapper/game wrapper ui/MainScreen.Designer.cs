namespace game_wrapper_ui
{
    partial class MainScreen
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
            splitContainer1 = new SplitContainer();
            buttonRefreshList = new Button();
            labelProcess = new Label();
            listProcesses = new ListBox();
            buttonApplyConfig = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            numericScreenResW = new NumericUpDown();
            numericScreenResH = new NumericUpDown();
            numericRAM = new NumericUpDown();
            numericCPU_CoreCount = new NumericUpDown();
            labelResWidth = new Label();
            labelResHeight = new Label();
            labelRAM = new Label();
            labelCPU_Core = new Label();
            tableResources = new Label();
            checkBoxCrosshair = new CheckBox();
            comboBoxWindowStyle = new ComboBox();
            labelWindowStyle = new Label();
            label1 = new Label();
            checkBox_FullscreenOverlay = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericScreenResW).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericScreenResH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericRAM).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericCPU_CoreCount).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(12, 12);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(buttonRefreshList);
            splitContainer1.Panel1.Controls.Add(labelProcess);
            splitContainer1.Panel1.Controls.Add(listProcesses);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint_1;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(buttonApplyConfig);
            splitContainer1.Panel2.Controls.Add(tableLayoutPanel1);
            splitContainer1.Size = new Size(776, 363);
            splitContainer1.SplitterDistance = 466;
            splitContainer1.TabIndex = 0;
            // 
            // buttonRefreshList
            // 
            buttonRefreshList.Location = new Point(360, 313);
            buttonRefreshList.Name = "buttonRefreshList";
            buttonRefreshList.Size = new Size(103, 47);
            buttonRefreshList.TabIndex = 3;
            buttonRefreshList.Text = "Refresh";
            buttonRefreshList.UseVisualStyleBackColor = true;
            buttonRefreshList.Click += button1_Click;
            // 
            // labelProcess
            // 
            labelProcess.AutoSize = true;
            labelProcess.Location = new Point(10, 326);
            labelProcess.Name = "labelProcess";
            labelProcess.Size = new Size(140, 15);
            labelProcess.TabIndex = 1;
            labelProcess.Text = "Selected Process: [Name]";
            labelProcess.UseMnemonic = false;
            labelProcess.Click += label1_Click;
            // 
            // listProcesses
            // 
            listProcesses.FormattingEnabled = true;
            listProcesses.Location = new Point(3, 3);
            listProcesses.Name = "listProcesses";
            listProcesses.Size = new Size(460, 304);
            listProcesses.TabIndex = 0;
            listProcesses.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // buttonApplyConfig
            // 
            buttonApplyConfig.Location = new Point(188, 313);
            buttonApplyConfig.Name = "buttonApplyConfig";
            buttonApplyConfig.Size = new Size(115, 47);
            buttonApplyConfig.TabIndex = 1;
            buttonApplyConfig.Text = "Apply";
            buttonApplyConfig.UseVisualStyleBackColor = true;
            buttonApplyConfig.Click += buttonApplyConfig_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59.6666679F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40.3333321F));
            tableLayoutPanel1.Controls.Add(numericScreenResW, 1, 1);
            tableLayoutPanel1.Controls.Add(numericScreenResH, 1, 2);
            tableLayoutPanel1.Controls.Add(numericRAM, 1, 3);
            tableLayoutPanel1.Controls.Add(numericCPU_CoreCount, 1, 4);
            tableLayoutPanel1.Controls.Add(labelResWidth, 0, 1);
            tableLayoutPanel1.Controls.Add(labelResHeight, 0, 2);
            tableLayoutPanel1.Controls.Add(labelRAM, 0, 3);
            tableLayoutPanel1.Controls.Add(labelCPU_Core, 0, 4);
            tableLayoutPanel1.Controls.Add(tableResources, 0, 0);
            tableLayoutPanel1.Controls.Add(checkBoxCrosshair, 1, 8);
            tableLayoutPanel1.Controls.Add(comboBoxWindowStyle, 1, 6);
            tableLayoutPanel1.Controls.Add(labelWindowStyle, 0, 6);
            tableLayoutPanel1.Controls.Add(label1, 0, 7);
            tableLayoutPanel1.Controls.Add(checkBox_FullscreenOverlay, 1, 7);
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 9;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
            tableLayoutPanel1.Size = new Size(300, 304);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // numericScreenResW
            // 
            numericScreenResW.Location = new Point(182, 21);
            numericScreenResW.Name = "numericScreenResW";
            numericScreenResW.Size = new Size(115, 23);
            numericScreenResW.TabIndex = 0;
            // 
            // numericScreenResH
            // 
            numericScreenResH.Location = new Point(182, 50);
            numericScreenResH.Name = "numericScreenResH";
            numericScreenResH.Size = new Size(115, 23);
            numericScreenResH.TabIndex = 1;
            // 
            // numericRAM
            // 
            numericRAM.Location = new Point(182, 77);
            numericRAM.Name = "numericRAM";
            numericRAM.Size = new Size(115, 23);
            numericRAM.TabIndex = 2;
            // 
            // numericCPU_CoreCount
            // 
            numericCPU_CoreCount.Location = new Point(182, 104);
            numericCPU_CoreCount.Name = "numericCPU_CoreCount";
            numericCPU_CoreCount.Size = new Size(115, 23);
            numericCPU_CoreCount.TabIndex = 3;
            // 
            // labelResWidth
            // 
            labelResWidth.Location = new Point(3, 18);
            labelResWidth.Name = "labelResWidth";
            labelResWidth.Size = new Size(173, 29);
            labelResWidth.TabIndex = 4;
            labelResWidth.Text = "Resolution Width";
            labelResWidth.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelResHeight
            // 
            labelResHeight.Location = new Point(3, 47);
            labelResHeight.Name = "labelResHeight";
            labelResHeight.Size = new Size(173, 27);
            labelResHeight.TabIndex = 5;
            labelResHeight.Text = "Resolution Height";
            labelResHeight.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelRAM
            // 
            labelRAM.Location = new Point(3, 74);
            labelRAM.Name = "labelRAM";
            labelRAM.Size = new Size(173, 27);
            labelRAM.TabIndex = 6;
            labelRAM.Text = "RAM";
            labelRAM.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelCPU_Core
            // 
            labelCPU_Core.Location = new Point(3, 101);
            labelCPU_Core.Name = "labelCPU_Core";
            labelCPU_Core.Size = new Size(173, 26);
            labelCPU_Core.TabIndex = 7;
            labelCPU_Core.Text = "CPU Core(s)";
            labelCPU_Core.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableResources
            // 
            tableResources.Location = new Point(3, 0);
            tableResources.Name = "tableResources";
            tableResources.Size = new Size(173, 18);
            tableResources.TabIndex = 8;
            tableResources.Text = "Resource Manager";
            tableResources.Click += tableResources_Click;
            // 
            // checkBoxCrosshair
            // 
            checkBoxCrosshair.AutoSize = true;
            checkBoxCrosshair.Location = new Point(182, 200);
            checkBoxCrosshair.Name = "checkBoxCrosshair";
            checkBoxCrosshair.Size = new Size(100, 19);
            checkBoxCrosshair.TabIndex = 11;
            checkBoxCrosshair.Text = "Add Crosshair";
            checkBoxCrosshair.UseVisualStyleBackColor = true;
            checkBoxCrosshair.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // comboBoxWindowStyle
            // 
            comboBoxWindowStyle.FormattingEnabled = true;
            comboBoxWindowStyle.Location = new Point(182, 133);
            comboBoxWindowStyle.Name = "comboBoxWindowStyle";
            comboBoxWindowStyle.Size = new Size(115, 23);
            comboBoxWindowStyle.TabIndex = 9;
            comboBoxWindowStyle.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // labelWindowStyle
            // 
            labelWindowStyle.Location = new Point(3, 130);
            labelWindowStyle.Name = "labelWindowStyle";
            labelWindowStyle.Size = new Size(173, 36);
            labelWindowStyle.TabIndex = 10;
            labelWindowStyle.Text = "Window Style";
            labelWindowStyle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(3, 166);
            label1.Name = "label1";
            label1.Size = new Size(173, 31);
            label1.TabIndex = 13;
            label1.Text = "Force Fullscreen Overlay (30 FPS)";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click_2;
            // 
            // checkBox_FullscreenOverlay
            // 
            checkBox_FullscreenOverlay.AutoSize = true;
            checkBox_FullscreenOverlay.Location = new Point(182, 169);
            checkBox_FullscreenOverlay.Name = "checkBox_FullscreenOverlay";
            checkBox_FullscreenOverlay.Size = new Size(15, 14);
            checkBox_FullscreenOverlay.TabIndex = 14;
            checkBox_FullscreenOverlay.UseVisualStyleBackColor = true;
            checkBox_FullscreenOverlay.CheckedChanged += checkBox_FullscreenOverlay_CheckedChanged;
            // 
            // MainScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Name = "MainScreen";
            Text = "Form1";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericScreenResW).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericScreenResH).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericRAM).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericCPU_CoreCount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private ListBox listProcesses;
        private Label labelProcess;
        private Button buttonRefreshList;
        private TableLayoutPanel tableLayoutPanel1;
        private NumericUpDown numericScreenResW;
        private NumericUpDown numericScreenResH;
        private NumericUpDown numericRAM;
        private NumericUpDown numericCPU_CoreCount;
        private Label labelResWidth;
        private Label labelResHeight;
        private Label labelRAM;
        private Label labelCPU_Core;
        private Label tableResources;
        private Button buttonApplyConfig;
        private ComboBox comboBoxWindowStyle;
        private Label labelWindowStyle;
        private CheckBox checkBoxCrosshair;
        private Label label1;
        private CheckBox checkBox_FullscreenOverlay;
    }
}
