namespace OgrenciAPP
{
    partial class MainForm
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_cikis = new System.Windows.Forms.ToolStripMenuItem();
            this.ögrenciİşlemleriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_ogrenciFormu = new System.Windows.Forms.ToolStripMenuItem();
            this.statStrip = new System.Windows.Forms.StatusStrip();
            this.kullanıcıYönetimiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuKullaniciislemleri = new System.Windows.Forms.ToolStripMenuItem();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.statStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem,
            this.ögrenciİşlemleriToolStripMenuItem,
            this.kullanıcıYönetimiToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyaToolStripMenuItem
            // 
            this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_cikis});
            this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(51, 20);
            this.dosyaToolStripMenuItem.Text = "Dosya";
            // 
            // menu_cikis
            // 
            this.menu_cikis.Name = "menu_cikis";
            this.menu_cikis.Size = new System.Drawing.Size(99, 22);
            this.menu_cikis.Text = "&Cıkış";
            this.menu_cikis.Click += new System.EventHandler(this.menu_cikis_Click);
            // 
            // ögrenciİşlemleriToolStripMenuItem
            // 
            this.ögrenciİşlemleriToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu_ogrenciFormu});
            this.ögrenciİşlemleriToolStripMenuItem.Name = "ögrenciİşlemleriToolStripMenuItem";
            this.ögrenciİşlemleriToolStripMenuItem.Size = new System.Drawing.Size(108, 20);
            this.ögrenciİşlemleriToolStripMenuItem.Text = "Ögrenci İşlemleri";
            // 
            // menu_ogrenciFormu
            // 
            this.menu_ogrenciFormu.Name = "menu_ogrenciFormu";
            this.menu_ogrenciFormu.Size = new System.Drawing.Size(180, 22);
            this.menu_ogrenciFormu.Text = "Öğrenci &Formu";
            this.menu_ogrenciFormu.Click += new System.EventHandler(this.menu_ogrenciFormu_Click);
            // 
            // statStrip
            // 
            this.statStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statStrip.Location = new System.Drawing.Point(0, 428);
            this.statStrip.Name = "statStrip";
            this.statStrip.Size = new System.Drawing.Size(800, 22);
            this.statStrip.TabIndex = 4;
            this.statStrip.Text = "statusStrip1";
            // 
            // kullanıcıYönetimiToolStripMenuItem
            // 
            this.kullanıcıYönetimiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuKullaniciislemleri});
            this.kullanıcıYönetimiToolStripMenuItem.Name = "kullanıcıYönetimiToolStripMenuItem";
            this.kullanıcıYönetimiToolStripMenuItem.Size = new System.Drawing.Size(114, 20);
            this.kullanıcıYönetimiToolStripMenuItem.Text = "Kullanıcı Yönetimi";
            // 
            // menuKullaniciislemleri
            // 
            this.menuKullaniciislemleri.Name = "menuKullaniciislemleri";
            this.menuKullaniciislemleri.Size = new System.Drawing.Size(180, 22);
            this.menuKullaniciislemleri.Text = "Kullanıcı İşlemleri";
            this.menuKullaniciislemleri.Click += new System.EventHandler(this.menuKullaniciislemleri_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(74, 17);
            this.statusLabel.Text = "Öğrenci APP";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.statStrip);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Ögrenci APP";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statStrip.ResumeLayout(false);
            this.statStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menu_cikis;
        private System.Windows.Forms.ToolStripMenuItem ögrenciİşlemleriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menu_ogrenciFormu;
        private System.Windows.Forms.StatusStrip statStrip;
        private System.Windows.Forms.ToolStripMenuItem kullanıcıYönetimiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuKullaniciislemleri;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}

