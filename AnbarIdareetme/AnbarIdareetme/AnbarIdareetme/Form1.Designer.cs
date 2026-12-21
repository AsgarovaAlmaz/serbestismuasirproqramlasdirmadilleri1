namespace AnbarIdareetme
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var labelFont = new System.Drawing.Font("Segoe UI Semibold", 9F);
            var inputFont = new System.Drawing.Font("Segoe UI", 10.5F);
            var labelColor = System.Drawing.Color.FromArgb(100, 116, 139);
            var darkText = System.Drawing.Color.FromArgb(30, 41, 59);
            var headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            var cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            var altStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblCard1Title = new System.Windows.Forms.Label();
            this.lblCard1Value = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblCard2Title = new System.Windows.Forms.Label();
            this.lblCard2Value = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblCard3Title = new System.Windows.Forms.Label();
            this.lblCard3Value = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblCard4Title = new System.Windows.Forms.Label();
            this.lblCard4Value = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblMove = new System.Windows.Forms.Label();
            this.nudMove = new System.Windows.Forms.NumericUpDown();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnOut = new System.Windows.Forms.Button();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.lblMin = new System.Windows.Forms.Label();
            this.nudMin = new System.Windows.Forms.NumericUpDown();
            this.lblBuy = new System.Windows.Forms.Label();
            this.nudBuy = new System.Windows.Forms.NumericUpDown();
            this.lblSell = new System.Windows.Forms.Label();
            this.nudSell = new System.Windows.Forms.NumericUpDown();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.pnlPrice = new System.Windows.Forms.Panel();
            this.lblPriceCaption = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblMargin = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMove)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBuy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSell)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.pnlPrice.SuspendLayout();
            this.SuspendLayout();

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(15, 35, 52);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(15, 35, 52);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cellStyle.ForeColor = darkText;
            cellStyle.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(204, 245, 240);
            cellStyle.SelectionForeColor = darkText;
            altStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            altStyle.SelectionBackColor = System.Drawing.Color.FromArgb(204, 245, 240);
            altStyle.SelectionForeColor = darkText;

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 35, 52);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1280, 84);
            this.pnlHeader.TabIndex = 1;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Controls.Add(this.pnlAccent);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblDate);

            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAccent.Size = new System.Drawing.Size(1280, 3);
            this.pnlAccent.Name = "pnlAccent";

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 10);
            this.lblTitle.Text = "Anbar İdarəetmə Sistemi";
            this.lblTitle.Name = "lblTitle";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(176, 196, 210);
            this.lblSubtitle.Location = new System.Drawing.Point(27, 52);
            this.lblSubtitle.Text = "Məhsul uçotu, mədaxil, məxaric və qalıqların izlənməsi";
            this.lblSubtitle.Name = "lblSubtitle";

            this.lblDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblDate.Location = new System.Drawing.Point(1056, 30);
            this.lblDate.Size = new System.Drawing.Size(200, 24);
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDate.Name = "lblDate";

            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Padding = new System.Windows.Forms.Padding(20);
            this.pnlMain.TabIndex = 0;
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Controls.Add(this.pnlRight);
            this.pnlMain.Controls.Add(this.pnlLeft);

            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnlRight.TabIndex = 1;
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Controls.Add(this.dgv);
            this.pnlRight.Controls.Add(this.pnlButtons);
            this.pnlRight.Controls.Add(this.pnlSearch);
            this.pnlRight.Controls.Add(this.pnlStats);

            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Size = new System.Drawing.Size(420, 656);
            this.pnlLeft.TabIndex = 0;
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Controls.Add(this.lblCardTitle);
            this.pnlLeft.Controls.Add(this.lblName);
            this.pnlLeft.Controls.Add(this.txtName);
            this.pnlLeft.Controls.Add(this.lblCode);
            this.pnlLeft.Controls.Add(this.txtCode);
            this.pnlLeft.Controls.Add(this.lblCategory);
            this.pnlLeft.Controls.Add(this.cmbCategory);
            this.pnlLeft.Controls.Add(this.lblUnit);
            this.pnlLeft.Controls.Add(this.cmbUnit);
            this.pnlLeft.Controls.Add(this.lblLocation);
            this.pnlLeft.Controls.Add(this.txtLocation);
            this.pnlLeft.Controls.Add(this.lblQty);
            this.pnlLeft.Controls.Add(this.nudQty);
            this.pnlLeft.Controls.Add(this.lblMin);
            this.pnlLeft.Controls.Add(this.nudMin);
            this.pnlLeft.Controls.Add(this.lblBuy);
            this.pnlLeft.Controls.Add(this.nudBuy);
            this.pnlLeft.Controls.Add(this.lblSell);
            this.pnlLeft.Controls.Add(this.nudSell);
            this.pnlLeft.Controls.Add(this.lblSupplier);
            this.pnlLeft.Controls.Add(this.txtSupplier);
            this.pnlLeft.Controls.Add(this.lblNote);
            this.pnlLeft.Controls.Add(this.txtNote);
            this.pnlLeft.Controls.Add(this.pnlPrice);
            this.pnlLeft.Controls.Add(this.btnSave);
            this.pnlLeft.Controls.Add(this.btnClear);

            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.AutoGenerateColumns = false;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgv.ColumnHeadersHeight = 40;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv.DefaultCellStyle = cellStyle;
            this.dgv.AlternatingRowsDefaultCellStyle = altStyle;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgv.MultiSelect = false;
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.RowTemplate.Height = 36;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.TabIndex = 1;
            this.dgv.Name = "dgv";

            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Size = new System.Drawing.Size(800, 62);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Controls.Add(this.btnEdit);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Controls.Add(this.lblMove);
            this.pnlButtons.Controls.Add(this.nudMove);
            this.pnlButtons.Controls.Add(this.btnIn);
            this.pnlButtons.Controls.Add(this.btnOut);

            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Size = new System.Drawing.Size(800, 54);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.cmbFilterCategory);
            this.pnlSearch.Controls.Add(this.cmbFilterStatus);

            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Size = new System.Drawing.Size(800, 90);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Controls.Add(this.pnlCard1);
            this.pnlStats.Controls.Add(this.pnlCard2);
            this.pnlStats.Controls.Add(this.pnlCard3);
            this.pnlStats.Controls.Add(this.pnlCard4);

            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Location = new System.Drawing.Point(0, 0);
            this.pnlCard1.Size = new System.Drawing.Size(190, 74);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Controls.Add(this.lblCard1Title);
            this.pnlCard1.Controls.Add(this.lblCard1Value);

            this.lblCard1Title.AutoSize = true;
            this.lblCard1Title.Font = labelFont;
            this.lblCard1Title.ForeColor = labelColor;
            this.lblCard1Title.Location = new System.Drawing.Point(16, 10);
            this.lblCard1Title.Text = "Ümumi məhsul";
            this.lblCard1Title.Name = "lblCard1Title";

            this.lblCard1Value.AutoSize = true;
            this.lblCard1Value.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCard1Value.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.lblCard1Value.Location = new System.Drawing.Point(14, 30);
            this.lblCard1Value.Text = "0";
            this.lblCard1Value.Name = "lblCard1Value";

            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Location = new System.Drawing.Point(203, 0);
            this.pnlCard2.Size = new System.Drawing.Size(190, 74);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Controls.Add(this.lblCard2Title);
            this.pnlCard2.Controls.Add(this.lblCard2Value);

            this.lblCard2Title.AutoSize = true;
            this.lblCard2Title.Font = labelFont;
            this.lblCard2Title.ForeColor = labelColor;
            this.lblCard2Title.Location = new System.Drawing.Point(16, 10);
            this.lblCard2Title.Text = "Anbar dəyəri";
            this.lblCard2Title.Name = "lblCard2Title";

            this.lblCard2Value.AutoSize = true;
            this.lblCard2Value.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCard2Value.ForeColor = System.Drawing.Color.FromArgb(180, 120, 10);
            this.lblCard2Value.Location = new System.Drawing.Point(14, 30);
            this.lblCard2Value.Text = "0.00 AZN";
            this.lblCard2Value.Name = "lblCard2Value";

            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Location = new System.Drawing.Point(406, 0);
            this.pnlCard3.Size = new System.Drawing.Size(190, 74);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Controls.Add(this.lblCard3Title);
            this.pnlCard3.Controls.Add(this.lblCard3Value);

            this.lblCard3Title.AutoSize = true;
            this.lblCard3Title.Font = labelFont;
            this.lblCard3Title.ForeColor = labelColor;
            this.lblCard3Title.Location = new System.Drawing.Point(16, 10);
            this.lblCard3Title.Text = "Az qalan məhsullar";
            this.lblCard3Title.Name = "lblCard3Title";

            this.lblCard3Value.AutoSize = true;
            this.lblCard3Value.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCard3Value.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblCard3Value.Location = new System.Drawing.Point(14, 30);
            this.lblCard3Value.Text = "0";
            this.lblCard3Value.Name = "lblCard3Value";

            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.Location = new System.Drawing.Point(609, 0);
            this.pnlCard4.Size = new System.Drawing.Size(190, 74);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Controls.Add(this.lblCard4Title);
            this.pnlCard4.Controls.Add(this.lblCard4Value);

            this.lblCard4Title.AutoSize = true;
            this.lblCard4Title.Font = labelFont;
            this.lblCard4Title.ForeColor = labelColor;
            this.lblCard4Title.Location = new System.Drawing.Point(16, 10);
            this.lblCard4Title.Text = "Bitən məhsullar";
            this.lblCard4Title.Name = "lblCard4Title";

            this.lblCard4Value.AutoSize = true;
            this.lblCard4Value.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCard4Value.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblCard4Value.Location = new System.Drawing.Point(14, 30);
            this.lblCard4Value.Text = "0";
            this.lblCard4Value.Name = "lblCard4Value";

            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = inputFont;
            this.txtSearch.Location = new System.Drawing.Point(0, 6);
            this.txtSearch.PlaceholderText = "Kod, ad, təchizatçı və ya rəf üzrə axtar...";
            this.txtSearch.Size = new System.Drawing.Size(330, 27);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.Name = "txtSearch";

            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.Font = inputFont;
            this.cmbFilterCategory.Location = new System.Drawing.Point(340, 6);
            this.cmbFilterCategory.Size = new System.Drawing.Size(220, 28);
            this.cmbFilterCategory.TabIndex = 1;
            this.cmbFilterCategory.Name = "cmbFilterCategory";

            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.Font = inputFont;
            this.cmbFilterStatus.Location = new System.Drawing.Point(570, 6);
            this.cmbFilterStatus.Size = new System.Drawing.Size(200, 28);
            this.cmbFilterStatus.TabIndex = 2;
            this.cmbFilterStatus.Name = "cmbFilterStatus";

            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(0, 14);
            this.btnEdit.Size = new System.Drawing.Size(120, 40);
            this.btnEdit.TabIndex = 0;
            this.btnEdit.Text = "Redaktə et";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Name = "btnEdit";

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(130, 14);
            this.btnDelete.Size = new System.Drawing.Size(90, 40);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "Sil";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Name = "btnDelete";

            this.lblMove.AutoSize = true;
            this.lblMove.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMove.ForeColor = labelColor;
            this.lblMove.Location = new System.Drawing.Point(250, 25);
            this.lblMove.Text = "Əməliyyat miqdarı:";
            this.lblMove.Name = "lblMove";

            this.nudMove.DecimalPlaces = 2;
            this.nudMove.Font = inputFont;
            this.nudMove.Location = new System.Drawing.Point(375, 20);
            this.nudMove.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudMove.Size = new System.Drawing.Size(90, 27);
            this.nudMove.TabIndex = 2;
            this.nudMove.ThousandsSeparator = true;
            this.nudMove.Name = "nudMove";

            this.btnIn.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIn.FlatAppearance.BorderSize = 0;
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Location = new System.Drawing.Point(480, 14);
            this.btnIn.Size = new System.Drawing.Size(150, 40);
            this.btnIn.TabIndex = 3;
            this.btnIn.Text = "Mədaxil";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Name = "btnIn";

            this.btnOut.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOut.FlatAppearance.BorderSize = 0;
            this.btnOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOut.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOut.ForeColor = System.Drawing.Color.White;
            this.btnOut.Location = new System.Drawing.Point(640, 14);
            this.btnOut.Size = new System.Drawing.Size(150, 40);
            this.btnOut.TabIndex = 4;
            this.btnOut.Text = "Məxaric";
            this.btnOut.UseVisualStyleBackColor = false;
            this.btnOut.Name = "btnOut";

            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = darkText;
            this.lblCardTitle.Location = new System.Drawing.Point(18, 14);
            this.lblCardTitle.Text = "Yeni məhsul";
            this.lblCardTitle.Name = "lblCardTitle";

            this.lblName.AutoSize = true;
            this.lblName.Font = labelFont;
            this.lblName.ForeColor = labelColor;
            this.lblName.Location = new System.Drawing.Point(20, 60);
            this.lblName.Text = "Məhsulun adı";
            this.lblName.Name = "lblName";

            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = inputFont;
            this.txtName.Location = new System.Drawing.Point(20, 80);
            this.txtName.PlaceholderText = "Məsələn: Samsung Galaxy A54 telefonu";
            this.txtName.Size = new System.Drawing.Size(380, 27);
            this.txtName.TabIndex = 0;
            this.txtName.Name = "txtName";

            this.lblCode.AutoSize = true;
            this.lblCode.Font = labelFont;
            this.lblCode.ForeColor = labelColor;
            this.lblCode.Location = new System.Drawing.Point(20, 122);
            this.lblCode.Text = "Məhsul kodu";
            this.lblCode.Name = "lblCode";

            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCode.Font = inputFont;
            this.txtCode.Location = new System.Drawing.Point(20, 142);
            this.txtCode.PlaceholderText = "Boş qalsa avtomatik verilir";
            this.txtCode.Size = new System.Drawing.Size(180, 27);
            this.txtCode.TabIndex = 1;
            this.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCode.Name = "txtCode";

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = labelFont;
            this.lblCategory.ForeColor = labelColor;
            this.lblCategory.Location = new System.Drawing.Point(220, 122);
            this.lblCategory.Text = "Kateqoriya";
            this.lblCategory.Name = "lblCategory";

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = inputFont;
            this.cmbCategory.Location = new System.Drawing.Point(220, 142);
            this.cmbCategory.Size = new System.Drawing.Size(180, 28);
            this.cmbCategory.TabIndex = 2;
            this.cmbCategory.Name = "cmbCategory";

            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = labelFont;
            this.lblUnit.ForeColor = labelColor;
            this.lblUnit.Location = new System.Drawing.Point(20, 184);
            this.lblUnit.Text = "Ölçü vahidi";
            this.lblUnit.Name = "lblUnit";

            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.Font = inputFont;
            this.cmbUnit.Location = new System.Drawing.Point(20, 204);
            this.cmbUnit.Size = new System.Drawing.Size(180, 28);
            this.cmbUnit.TabIndex = 3;
            this.cmbUnit.Name = "cmbUnit";

            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = labelFont;
            this.lblLocation.ForeColor = labelColor;
            this.lblLocation.Location = new System.Drawing.Point(220, 184);
            this.lblLocation.Text = "Rəf / yer";
            this.lblLocation.Name = "lblLocation";

            this.txtLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLocation.Font = inputFont;
            this.txtLocation.Location = new System.Drawing.Point(220, 204);
            this.txtLocation.PlaceholderText = "Məsələn: A-12";
            this.txtLocation.Size = new System.Drawing.Size(180, 27);
            this.txtLocation.TabIndex = 4;
            this.txtLocation.Name = "txtLocation";

            this.lblQty.AutoSize = true;
            this.lblQty.Font = labelFont;
            this.lblQty.ForeColor = labelColor;
            this.lblQty.Location = new System.Drawing.Point(20, 246);
            this.lblQty.Text = "Cari miqdar";
            this.lblQty.Name = "lblQty";

            this.nudQty.DecimalPlaces = 0;
            this.nudQty.Font = inputFont;
            this.nudQty.Location = new System.Drawing.Point(20, 266);
            this.nudQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudQty.Size = new System.Drawing.Size(180, 27);
            this.nudQty.TabIndex = 5;
            this.nudQty.ThousandsSeparator = true;
            this.nudQty.Name = "nudQty";

            this.lblMin.AutoSize = true;
            this.lblMin.Font = labelFont;
            this.lblMin.ForeColor = labelColor;
            this.lblMin.Location = new System.Drawing.Point(220, 246);
            this.lblMin.Text = "Minimum qalıq";
            this.lblMin.Name = "lblMin";

            this.nudMin.DecimalPlaces = 0;
            this.nudMin.Font = inputFont;
            this.nudMin.Location = new System.Drawing.Point(220, 266);
            this.nudMin.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudMin.Size = new System.Drawing.Size(180, 27);
            this.nudMin.TabIndex = 6;
            this.nudMin.ThousandsSeparator = true;
            this.nudMin.Name = "nudMin";

            this.lblBuy.AutoSize = true;
            this.lblBuy.Font = labelFont;
            this.lblBuy.ForeColor = labelColor;
            this.lblBuy.Location = new System.Drawing.Point(20, 308);
            this.lblBuy.Text = "Alış qiyməti (AZN)";
            this.lblBuy.Name = "lblBuy";

            this.nudBuy.DecimalPlaces = 2;
            this.nudBuy.Font = inputFont;
            this.nudBuy.Location = new System.Drawing.Point(20, 328);
            this.nudBuy.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudBuy.Size = new System.Drawing.Size(180, 27);
            this.nudBuy.TabIndex = 7;
            this.nudBuy.ThousandsSeparator = true;
            this.nudBuy.Name = "nudBuy";

            this.lblSell.AutoSize = true;
            this.lblSell.Font = labelFont;
            this.lblSell.ForeColor = labelColor;
            this.lblSell.Location = new System.Drawing.Point(220, 308);
            this.lblSell.Text = "Satış qiyməti (AZN)";
            this.lblSell.Name = "lblSell";

            this.nudSell.DecimalPlaces = 2;
            this.nudSell.Font = inputFont;
            this.nudSell.Location = new System.Drawing.Point(220, 328);
            this.nudSell.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudSell.Size = new System.Drawing.Size(180, 27);
            this.nudSell.TabIndex = 8;
            this.nudSell.ThousandsSeparator = true;
            this.nudSell.Name = "nudSell";

            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = labelFont;
            this.lblSupplier.ForeColor = labelColor;
            this.lblSupplier.Location = new System.Drawing.Point(20, 370);
            this.lblSupplier.Text = "Təchizatçı";
            this.lblSupplier.Name = "lblSupplier";

            this.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupplier.Font = inputFont;
            this.txtSupplier.Location = new System.Drawing.Point(20, 390);
            this.txtSupplier.PlaceholderText = "Təchizatçı şirkətin adı";
            this.txtSupplier.Size = new System.Drawing.Size(380, 27);
            this.txtSupplier.TabIndex = 9;
            this.txtSupplier.Name = "txtSupplier";

            this.lblNote.AutoSize = true;
            this.lblNote.Font = labelFont;
            this.lblNote.ForeColor = labelColor;
            this.lblNote.Location = new System.Drawing.Point(20, 432);
            this.lblNote.Text = "Qeyd";
            this.lblNote.Name = "lblNote";

            this.txtNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNote.Font = inputFont;
            this.txtNote.Location = new System.Drawing.Point(20, 452);
            this.txtNote.PlaceholderText = "Əlavə məlumat (istəyə bağlı)";
            this.txtNote.Size = new System.Drawing.Size(380, 27);
            this.txtNote.TabIndex = 10;
            this.txtNote.Name = "txtNote";

            this.pnlPrice.BackColor = System.Drawing.Color.FromArgb(230, 247, 245);
            this.pnlPrice.Location = new System.Drawing.Point(20, 498);
            this.pnlPrice.Size = new System.Drawing.Size(380, 62);
            this.pnlPrice.Name = "pnlPrice";
            this.pnlPrice.Controls.Add(this.lblPriceCaption);
            this.pnlPrice.Controls.Add(this.lblPrice);
            this.pnlPrice.Controls.Add(this.lblMargin);

            this.lblPriceCaption.AutoSize = true;
            this.lblPriceCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPriceCaption.ForeColor = labelColor;
            this.lblPriceCaption.Location = new System.Drawing.Point(14, 8);
            this.lblPriceCaption.Text = "Anbardakı dəyər (alış qiymətilə)";
            this.lblPriceCaption.Name = "lblPriceCaption";

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.lblPrice.Location = new System.Drawing.Point(12, 25);
            this.lblPrice.Text = "0.00 AZN";
            this.lblPrice.Name = "lblPrice";

            this.lblMargin.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblMargin.ForeColor = darkText;
            this.lblMargin.Location = new System.Drawing.Point(200, 30);
            this.lblMargin.Size = new System.Drawing.Size(168, 24);
            this.lblMargin.Text = "Mənfəət: 0.00 AZN";
            this.lblMargin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblMargin.Name = "lblMargin";

            this.btnSave.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 580);
            this.btnSave.Size = new System.Drawing.Size(250, 48);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Məhsulu əlavə et";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Name = "btnSave";

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnClear.ForeColor = darkText;
            this.btnClear.Location = new System.Drawing.Point(280, 580);
            this.btnClear.Size = new System.Drawing.Size(120, 48);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Təmizlə";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Name = "btnClear";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(238, 241, 246);
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1200, 780);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Anbar İdarəetmə Sistemi";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlStats.ResumeLayout(false);
            this.pnlStats.PerformLayout();
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlPrice.ResumeLayout(false);
            this.pnlPrice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMove)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBuy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSell)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCard1Value;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblCard2Value;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblCard3Title;
        private System.Windows.Forms.Label lblCard3Value;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblCard4Title;
        private System.Windows.Forms.Label lblCard4Value;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblMove;
        private System.Windows.Forms.NumericUpDown nudMove;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnOut;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.NumericUpDown nudMin;
        private System.Windows.Forms.Label lblBuy;
        private System.Windows.Forms.NumericUpDown nudBuy;
        private System.Windows.Forms.Label lblSell;
        private System.Windows.Forms.NumericUpDown nudSell;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Panel pnlPrice;
        private System.Windows.Forms.Label lblPriceCaption;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblMargin;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
    }
}
