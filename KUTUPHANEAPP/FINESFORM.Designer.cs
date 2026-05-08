namespace KUTUPHANEAPP
{
    partial class FINESFORM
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FINESFORM));
            this.gridControlFines = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridViewfınes = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlFines)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewfınes)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControlFines
            // 
            this.gridControlFines.Location = new System.Drawing.Point(12, 12);
            this.gridControlFines.MainView = this.gridViewfınes;
            this.gridControlFines.Name = "gridControlFines";
            this.gridControlFines.Size = new System.Drawing.Size(805, 624);
            this.gridControlFines.TabIndex = 0;
            this.gridControlFines.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewfınes});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.gridControlFines;
            this.gridView1.Name = "gridView1";
            // 
            // gridViewfınes
            // 
            this.gridViewfınes.GridControl = this.gridControlFines;
            this.gridViewfınes.Name = "gridViewfınes";
            this.gridViewfınes.OptionsView.ShowGroupPanel = false;
            // 
            // FINESFORM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 648);
            this.Controls.Add(this.gridControlFines);
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("FINESFORM.IconOptions.SvgImage")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FINESFORM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FINES FORM";
            this.Load += new System.EventHandler(this.FINESFORM_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControlFines)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewfınes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControlFines;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewfınes;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
    }
}