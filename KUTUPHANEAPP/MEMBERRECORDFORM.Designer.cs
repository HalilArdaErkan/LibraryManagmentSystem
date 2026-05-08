namespace KUTUPHANEAPP
{
    partial class MEMBERRECORDFORM
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MEMBERRECORDFORM));
            this.uYELERBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.kUTUPHANEDataSet1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.kUTUPHANEDataSet1 = new KUTUPHANEAPP.KUTUPHANEDataSet1();
            this.lbl_tamısım = new DevExpress.XtraEditors.LabelControl();
            this.lbl_tcno = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.txt_fullname = new DevExpress.XtraEditors.TextEdit();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.txt_registerdate = new System.Windows.Forms.DateTimePicker();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.pictureEdit1 = new DevExpress.XtraEditors.PictureEdit();
            this.txt_id = new DevExpress.XtraEditors.LabelControl();
            this.txt_phonenumber = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.txt_ıd = new DevExpress.XtraEditors.TextEdit();
            this.txt_address = new DevExpress.XtraEditors.TextEdit();
            this.txt_email = new DevExpress.XtraEditors.TextEdit();
            this.txt_tcnumber = new DevExpress.XtraEditors.TextEdit();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.btn_createmember = new System.Windows.Forms.Button();
            this.btn_deleteallmembers = new System.Windows.Forms.Button();
            this.btn_deletemember = new System.Windows.Forms.Button();
            this.btn_updatemember = new System.Windows.Forms.Button();
            this.btn_readmembers = new System.Windows.Forms.Button();
            this.uYELERTableAdapter = new KUTUPHANEAPP.KUTUPHANEDataSet1TableAdapters.UYELERTableAdapter();
            this.uYELERBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.gridViewveriTablosu = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTAMISIM = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTCNO = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEMAIL = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colADRES = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTELEFON = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKAYITTARIHI = new DevExpress.XtraGrid.Columns.GridColumn();
            this.veriTablosu = new DevExpress.XtraGrid.GridControl();
            ((System.ComponentModel.ISupportInitialize)(this.uYELERBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kUTUPHANEDataSet1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kUTUPHANEDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_fullname.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_phonenumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_ıd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_address.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_email.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_tcnumber.Properties)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uYELERBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewveriTablosu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.veriTablosu)).BeginInit();
            this.SuspendLayout();
            // 
            // uYELERBindingSource
            // 
            this.uYELERBindingSource.DataMember = "UYELER";
            this.uYELERBindingSource.DataSource = this.kUTUPHANEDataSet1BindingSource;
            // 
            // kUTUPHANEDataSet1BindingSource
            // 
            this.kUTUPHANEDataSet1BindingSource.DataSource = this.kUTUPHANEDataSet1;
            this.kUTUPHANEDataSet1BindingSource.Position = 0;
            // 
            // kUTUPHANEDataSet1
            // 
            this.kUTUPHANEDataSet1.DataSetName = "KUTUPHANEDataSet1";
            this.kUTUPHANEDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lbl_tamısım
            // 
            this.lbl_tamısım.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_tamısım.Appearance.Options.UseFont = true;
            this.lbl_tamısım.ImageAlignToText = DevExpress.XtraEditors.ImageAlignToText.LeftBottom;
            this.lbl_tamısım.ImageOptions.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.lbl_tamısım.Location = new System.Drawing.Point(31, 244);
            this.lbl_tamısım.Margin = new System.Windows.Forms.Padding(4);
            this.lbl_tamısım.Name = "lbl_tamısım";
            this.lbl_tamısım.Size = new System.Drawing.Size(85, 21);
            this.lbl_tamısım.TabIndex = 2;
            this.lbl_tamısım.Text = "FullName : ";
            // 
            // lbl_tcno
            // 
            this.lbl_tcno.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_tcno.Appearance.Options.UseFont = true;
            this.lbl_tcno.Location = new System.Drawing.Point(31, 302);
            this.lbl_tcno.Margin = new System.Windows.Forms.Padding(4);
            this.lbl_tcno.Name = "lbl_tcno";
            this.lbl_tcno.Size = new System.Drawing.Size(87, 21);
            this.lbl_tcno.TabIndex = 3;
            this.lbl_tcno.Text = "TcNumber :";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(46, 357);
            this.labelControl3.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(57, 21);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Email : ";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(31, 415);
            this.labelControl4.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(76, 21);
            this.labelControl4.TabIndex = 5;
            this.labelControl4.Text = "Address : ";
            // 
            // txt_fullname
            // 
            this.txt_fullname.Location = new System.Drawing.Point(164, 241);
            this.txt_fullname.Margin = new System.Windows.Forms.Padding(4);
            this.txt_fullname.Name = "txt_fullname";
            this.txt_fullname.Properties.Appearance.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_fullname.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_fullname.Properties.Appearance.Options.UseBackColor = true;
            this.txt_fullname.Properties.Appearance.Options.UseFont = true;
            this.txt_fullname.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.txt_fullname.Size = new System.Drawing.Size(216, 26);
            this.txt_fullname.TabIndex = 6;
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.xtraTabControl1.Location = new System.Drawing.Point(761, 33);
            this.xtraTabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(405, 642);
            this.xtraTabControl1.TabIndex = 7;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Appearance.PageClient.BackColor = System.Drawing.SystemColors.ControlDark;
            this.xtraTabPage1.Appearance.PageClient.Options.UseBackColor = true;
            this.xtraTabPage1.Controls.Add(this.txt_registerdate);
            this.xtraTabPage1.Controls.Add(this.labelControl2);
            this.xtraTabPage1.Controls.Add(this.pictureEdit1);
            this.xtraTabPage1.Controls.Add(this.txt_id);
            this.xtraTabPage1.Controls.Add(this.txt_phonenumber);
            this.xtraTabPage1.Controls.Add(this.lbl_tamısım);
            this.xtraTabPage1.Controls.Add(this.labelControl1);
            this.xtraTabPage1.Controls.Add(this.txt_ıd);
            this.xtraTabPage1.Controls.Add(this.txt_address);
            this.xtraTabPage1.Controls.Add(this.txt_fullname);
            this.xtraTabPage1.Controls.Add(this.labelControl4);
            this.xtraTabPage1.Controls.Add(this.txt_email);
            this.xtraTabPage1.Controls.Add(this.lbl_tcno);
            this.xtraTabPage1.Controls.Add(this.txt_tcnumber);
            this.xtraTabPage1.Controls.Add(this.labelControl3);
            this.xtraTabPage1.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("xtraTabPage1.ImageOptions.SvgImage")));
            this.xtraTabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(403, 584);
            this.xtraTabPage1.Text = "Person Info";
            // 
            // txt_registerdate
            // 
            this.txt_registerdate.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.txt_registerdate.Location = new System.Drawing.Point(164, 530);
            this.txt_registerdate.Name = "txt_registerdate";
            this.txt_registerdate.Size = new System.Drawing.Size(228, 28);
            this.txt_registerdate.TabIndex = 17;
            this.txt_registerdate.ValueChanged += new System.EventHandler(this.txt_yayintarihi_ValueChanged);
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(18, 530);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(119, 21);
            this.labelControl2.TabIndex = 16;
            this.labelControl2.Text = "Register Date : ";
            // 
            // pictureEdit1
            // 
            this.pictureEdit1.EditValue = ((object)(resources.GetObject("pictureEdit1.EditValue")));
            this.pictureEdit1.Location = new System.Drawing.Point(143, 30);
            this.pictureEdit1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureEdit1.Name = "pictureEdit1";
            this.pictureEdit1.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pictureEdit1.Size = new System.Drawing.Size(130, 130);
            this.pictureEdit1.TabIndex = 0;
            // 
            // txt_id
            // 
            this.txt_id.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_id.Appearance.Options.UseFont = true;
            this.txt_id.Location = new System.Drawing.Point(22, 189);
            this.txt_id.Margin = new System.Windows.Forms.Padding(4);
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(96, 21);
            this.txt_id.TabIndex = 14;
            this.txt_id.Text = "Member İd : ";
            // 
            // txt_phonenumber
            // 
            this.txt_phonenumber.Cursor = System.Windows.Forms.Cursors.Default;
            this.txt_phonenumber.Location = new System.Drawing.Point(164, 468);
            this.txt_phonenumber.Margin = new System.Windows.Forms.Padding(4);
            this.txt_phonenumber.Name = "txt_phonenumber";
            this.txt_phonenumber.Properties.Appearance.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_phonenumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_phonenumber.Properties.Appearance.Options.UseBackColor = true;
            this.txt_phonenumber.Properties.Appearance.Options.UseFont = true;
            this.txt_phonenumber.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.txt_phonenumber.Size = new System.Drawing.Size(216, 26);
            this.txt_phonenumber.TabIndex = 11;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(16, 471);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(124, 21);
            this.labelControl1.TabIndex = 10;
            this.labelControl1.Text = "Phone Number : ";
            // 
            // txt_ıd
            // 
            this.txt_ıd.Enabled = false;
            this.txt_ıd.Location = new System.Drawing.Point(164, 187);
            this.txt_ıd.Margin = new System.Windows.Forms.Padding(4);
            this.txt_ıd.Name = "txt_ıd";
            this.txt_ıd.Properties.Appearance.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_ıd.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_ıd.Properties.Appearance.Options.UseBackColor = true;
            this.txt_ıd.Properties.Appearance.Options.UseFont = true;
            this.txt_ıd.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.txt_ıd.Size = new System.Drawing.Size(216, 26);
            this.txt_ıd.TabIndex = 15;
            // 
            // txt_address
            // 
            this.txt_address.Location = new System.Drawing.Point(164, 412);
            this.txt_address.Margin = new System.Windows.Forms.Padding(4);
            this.txt_address.Name = "txt_address";
            this.txt_address.Properties.Appearance.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_address.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_address.Properties.Appearance.Options.UseBackColor = true;
            this.txt_address.Properties.Appearance.Options.UseFont = true;
            this.txt_address.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.txt_address.Size = new System.Drawing.Size(216, 26);
            this.txt_address.TabIndex = 9;
            // 
            // txt_email
            // 
            this.txt_email.Location = new System.Drawing.Point(164, 354);
            this.txt_email.Margin = new System.Windows.Forms.Padding(4);
            this.txt_email.Name = "txt_email";
            this.txt_email.Properties.Appearance.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_email.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_email.Properties.Appearance.Options.UseBackColor = true;
            this.txt_email.Properties.Appearance.Options.UseFont = true;
            this.txt_email.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.txt_email.Size = new System.Drawing.Size(216, 26);
            this.txt_email.TabIndex = 8;
            // 
            // txt_tcnumber
            // 
            this.txt_tcnumber.Location = new System.Drawing.Point(164, 299);
            this.txt_tcnumber.Margin = new System.Windows.Forms.Padding(4);
            this.txt_tcnumber.Name = "txt_tcnumber";
            this.txt_tcnumber.Properties.Appearance.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txt_tcnumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txt_tcnumber.Properties.Appearance.Options.UseBackColor = true;
            this.txt_tcnumber.Properties.Appearance.Options.UseFont = true;
            this.txt_tcnumber.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.txt_tcnumber.Size = new System.Drawing.Size(216, 26);
            this.txt_tcnumber.TabIndex = 7;
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Appearance.PageClient.BackColor = System.Drawing.SystemColors.ControlDark;
            this.xtraTabPage2.Appearance.PageClient.Options.UseBackColor = true;
            this.xtraTabPage2.Controls.Add(this.btn_createmember);
            this.xtraTabPage2.Controls.Add(this.btn_deleteallmembers);
            this.xtraTabPage2.Controls.Add(this.btn_deletemember);
            this.xtraTabPage2.Controls.Add(this.btn_updatemember);
            this.xtraTabPage2.Controls.Add(this.btn_readmembers);
            this.xtraTabPage2.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("xtraTabPage2.ImageOptions.SvgImage")));
            this.xtraTabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(403, 584);
            this.xtraTabPage2.Text = "Process";
            // 
            // btn_createmember
            // 
            this.btn_createmember.BackColor = System.Drawing.SystemColors.Highlight;
            this.btn_createmember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btn_createmember.Location = new System.Drawing.Point(109, 55);
            this.btn_createmember.Name = "btn_createmember";
            this.btn_createmember.Size = new System.Drawing.Size(202, 57);
            this.btn_createmember.TabIndex = 9;
            this.btn_createmember.Text = "Create Member";
            this.btn_createmember.UseVisualStyleBackColor = false;
            this.btn_createmember.Click += new System.EventHandler(this.btn_createmember_Click);
            // 
            // btn_deleteallmembers
            // 
            this.btn_deleteallmembers.BackColor = System.Drawing.SystemColors.Highlight;
            this.btn_deleteallmembers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btn_deleteallmembers.Location = new System.Drawing.Point(109, 455);
            this.btn_deleteallmembers.Name = "btn_deleteallmembers";
            this.btn_deleteallmembers.Size = new System.Drawing.Size(202, 57);
            this.btn_deleteallmembers.TabIndex = 13;
            this.btn_deleteallmembers.Text = "Delete All Members";
            this.btn_deleteallmembers.UseVisualStyleBackColor = false;
            this.btn_deleteallmembers.Click += new System.EventHandler(this.btn_deleteallmembers_Click_1);
            // 
            // btn_deletemember
            // 
            this.btn_deletemember.BackColor = System.Drawing.SystemColors.Highlight;
            this.btn_deletemember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btn_deletemember.Location = new System.Drawing.Point(109, 155);
            this.btn_deletemember.Name = "btn_deletemember";
            this.btn_deletemember.Size = new System.Drawing.Size(202, 57);
            this.btn_deletemember.TabIndex = 10;
            this.btn_deletemember.Text = "Delete Member";
            this.btn_deletemember.UseVisualStyleBackColor = false;
            this.btn_deletemember.Click += new System.EventHandler(this.btn_deletemember_Click_1);
            // 
            // btn_updatemember
            // 
            this.btn_updatemember.BackColor = System.Drawing.SystemColors.Highlight;
            this.btn_updatemember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btn_updatemember.Location = new System.Drawing.Point(109, 255);
            this.btn_updatemember.Name = "btn_updatemember";
            this.btn_updatemember.Size = new System.Drawing.Size(202, 57);
            this.btn_updatemember.TabIndex = 11;
            this.btn_updatemember.Text = "Update Member";
            this.btn_updatemember.UseVisualStyleBackColor = false;
            this.btn_updatemember.Click += new System.EventHandler(this.btn_updatemember_Click_1);
            // 
            // btn_readmembers
            // 
            this.btn_readmembers.BackColor = System.Drawing.SystemColors.Highlight;
            this.btn_readmembers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btn_readmembers.Location = new System.Drawing.Point(109, 355);
            this.btn_readmembers.Name = "btn_readmembers";
            this.btn_readmembers.Size = new System.Drawing.Size(202, 57);
            this.btn_readmembers.TabIndex = 12;
            this.btn_readmembers.Text = "Read Table";
            this.btn_readmembers.UseVisualStyleBackColor = false;
            this.btn_readmembers.Click += new System.EventHandler(this.btn_readmembers_Click_1);
            // 
            // uYELERTableAdapter
            // 
            this.uYELERTableAdapter.ClearBeforeFill = true;
            // 
            // uYELERBindingSource1
            // 
            this.uYELERBindingSource1.DataMember = "UYELER";
            this.uYELERBindingSource1.DataSource = this.kUTUPHANEDataSet1BindingSource;
            // 
            // gridViewveriTablosu
            // 
            this.gridViewveriTablosu.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.gridViewveriTablosu.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colID,
            this.colTAMISIM,
            this.colTCNO,
            this.colEMAIL,
            this.colADRES,
            this.colTELEFON,
            this.colKAYITTARIHI});
            this.gridViewveriTablosu.GridControl = this.veriTablosu;
            this.gridViewveriTablosu.Name = "gridViewveriTablosu";
            this.gridViewveriTablosu.OptionsView.ShowFooter = true;
            this.gridViewveriTablosu.OptionsView.ShowGroupPanel = false;
            this.gridViewveriTablosu.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gridView2_RowClick);
            // 
            // colID
            // 
            this.colID.FieldName = "ID";
            this.colID.MinWidth = 25;
            this.colID.Name = "colID";
            this.colID.Visible = true;
            this.colID.VisibleIndex = 0;
            this.colID.Width = 94;
            // 
            // colTAMISIM
            // 
            this.colTAMISIM.FieldName = "TAMISIM";
            this.colTAMISIM.MinWidth = 25;
            this.colTAMISIM.Name = "colTAMISIM";
            this.colTAMISIM.Visible = true;
            this.colTAMISIM.VisibleIndex = 1;
            this.colTAMISIM.Width = 94;
            // 
            // colTCNO
            // 
            this.colTCNO.FieldName = "TCNO";
            this.colTCNO.MinWidth = 25;
            this.colTCNO.Name = "colTCNO";
            this.colTCNO.Visible = true;
            this.colTCNO.VisibleIndex = 2;
            this.colTCNO.Width = 94;
            // 
            // colEMAIL
            // 
            this.colEMAIL.FieldName = "EMAIL";
            this.colEMAIL.MinWidth = 25;
            this.colEMAIL.Name = "colEMAIL";
            this.colEMAIL.Visible = true;
            this.colEMAIL.VisibleIndex = 3;
            this.colEMAIL.Width = 94;
            // 
            // colADRES
            // 
            this.colADRES.FieldName = "ADRES";
            this.colADRES.MinWidth = 25;
            this.colADRES.Name = "colADRES";
            this.colADRES.Visible = true;
            this.colADRES.VisibleIndex = 4;
            this.colADRES.Width = 94;
            // 
            // colTELEFON
            // 
            this.colTELEFON.FieldName = "TELEFON";
            this.colTELEFON.MinWidth = 25;
            this.colTELEFON.Name = "colTELEFON";
            this.colTELEFON.Visible = true;
            this.colTELEFON.VisibleIndex = 5;
            this.colTELEFON.Width = 94;
            // 
            // colKAYITTARIHI
            // 
            this.colKAYITTARIHI.FieldName = "KAYITTARIHI";
            this.colKAYITTARIHI.MinWidth = 25;
            this.colKAYITTARIHI.Name = "colKAYITTARIHI";
            this.colKAYITTARIHI.Visible = true;
            this.colKAYITTARIHI.VisibleIndex = 6;
            this.colKAYITTARIHI.Width = 94;
            // 
            // veriTablosu
            // 
            this.veriTablosu.DataSource = this.uYELERBindingSource1;
            this.veriTablosu.Location = new System.Drawing.Point(29, 34);
            this.veriTablosu.MainView = this.gridViewveriTablosu;
            this.veriTablosu.Name = "veriTablosu";
            this.veriTablosu.Size = new System.Drawing.Size(698, 641);
            this.veriTablosu.TabIndex = 8;
            this.veriTablosu.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewveriTablosu});
            // 
            // MEMBERRECORDFORM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 710);
            this.Controls.Add(this.veriTablosu);
            this.Controls.Add(this.xtraTabControl1);
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("MEMBERRECORDFORM.IconOptions.SvgImage")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MEMBERRECORDFORM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Member Record Form";
            this.Load += new System.EventHandler(this.MEMBERRECORDFORM_Load);
            ((System.ComponentModel.ISupportInitialize)(this.uYELERBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kUTUPHANEDataSet1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kUTUPHANEDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_fullname.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            this.xtraTabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_phonenumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_ıd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_address.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_email.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_tcnumber.Properties)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uYELERBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewveriTablosu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.veriTablosu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.LabelControl lbl_tamısım;
        private DevExpress.XtraEditors.LabelControl lbl_tcno;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit txt_fullname;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private DevExpress.XtraEditors.PictureEdit pictureEdit1;
        private DevExpress.XtraEditors.TextEdit txt_address;
        private DevExpress.XtraEditors.TextEdit txt_email;
        private DevExpress.XtraEditors.TextEdit txt_tcnumber;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit txt_phonenumber;
        private System.Windows.Forms.BindingSource kUTUPHANEDataSet1BindingSource;
        private KUTUPHANEDataSet1 kUTUPHANEDataSet1;
        private System.Windows.Forms.BindingSource uYELERBindingSource;
        private KUTUPHANEDataSet1TableAdapters.UYELERTableAdapter uYELERTableAdapter;
        private DevExpress.XtraEditors.LabelControl txt_id;
        private DevExpress.XtraEditors.TextEdit txt_ıd;
        private System.Windows.Forms.BindingSource uYELERBindingSource1;
        private System.Windows.Forms.Button btn_createmember;
        private System.Windows.Forms.Button btn_deleteallmembers;
        private System.Windows.Forms.Button btn_readmembers;
        private System.Windows.Forms.Button btn_updatemember;
        private System.Windows.Forms.Button btn_deletemember;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewveriTablosu;
        private DevExpress.XtraGrid.Columns.GridColumn colID;
        private DevExpress.XtraGrid.Columns.GridColumn colTAMISIM;
        private DevExpress.XtraGrid.Columns.GridColumn colTCNO;
        private DevExpress.XtraGrid.Columns.GridColumn colEMAIL;
        private DevExpress.XtraGrid.Columns.GridColumn colADRES;
        private DevExpress.XtraGrid.Columns.GridColumn colTELEFON;
        private DevExpress.XtraGrid.Columns.GridColumn colKAYITTARIHI;
        private DevExpress.XtraGrid.GridControl veriTablosu;
        private System.Windows.Forms.DateTimePicker txt_registerdate;
    }
}