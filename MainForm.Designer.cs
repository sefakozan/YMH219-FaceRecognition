namespace YMH219_FaceRecognition;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    // Sol menü
    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Label lblBrand;
    private System.Windows.Forms.Label lblBrandSub;
    private System.Windows.Forms.Label lblSource;
    private ModernButton btnCamera;
    private ModernButton btnOpenImage;
    private ModernButton btnSnapshot;
    private System.Windows.Forms.Label lblEnroll;
    private System.Windows.Forms.TextBox txtPerson;
    private ModernButton btnAddSample;
    private System.Windows.Forms.Label lblModel;
    private ModernButton btnTrain;
    private System.Windows.Forms.Label lblModelState;
    private System.Windows.Forms.Label lblFooter;

    // Orta alan
    private System.Windows.Forms.PictureBox pictureBox;
    private System.Windows.Forms.CheckBox chkBlur;
    private ModernButton btnSaveFaces;
    private System.Windows.Forms.Label lblThreshold;
    private System.Windows.Forms.TrackBar trackThreshold;
    private System.Windows.Forms.Label lblThresholdHint;
    private CardPanel cardHistory;
    private DarkListView lvHistory;

    // Sağ panel
    private CardPanel cardResult;
    private SimilarityGauge gauge;
    private CardPanel cardPeople;
    private DarkListView lvPeople;
    private System.Windows.Forms.Panel pnlPeopleButtons;
    private ModernButton btnDeletePerson;
    private ModernButton btnOpenFolder;

    // Durum çubuğu
    private System.Windows.Forms.Panel pnlStatus;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblFaceCount;

    private System.Windows.Forms.Timer camTimer;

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
        this.components = new System.ComponentModel.Container();
        this.pnlSidebar = new System.Windows.Forms.Panel();
        this.lblBrand = new System.Windows.Forms.Label();
        this.lblBrandSub = new System.Windows.Forms.Label();
        this.lblSource = new System.Windows.Forms.Label();
        this.btnCamera = new ModernButton();
        this.btnOpenImage = new ModernButton();
        this.btnSnapshot = new ModernButton();
        this.lblEnroll = new System.Windows.Forms.Label();
        this.txtPerson = new System.Windows.Forms.TextBox();
        this.btnAddSample = new ModernButton();
        this.lblModel = new System.Windows.Forms.Label();
        this.btnTrain = new ModernButton();
        this.lblModelState = new System.Windows.Forms.Label();
        this.lblFooter = new System.Windows.Forms.Label();
        this.pictureBox = new System.Windows.Forms.PictureBox();
        this.chkBlur = new System.Windows.Forms.CheckBox();
        this.btnSaveFaces = new ModernButton();
        this.lblThreshold = new System.Windows.Forms.Label();
        this.trackThreshold = new System.Windows.Forms.TrackBar();
        this.lblThresholdHint = new System.Windows.Forms.Label();
        this.cardHistory = new CardPanel();
        this.lvHistory = new DarkListView();
        this.cardResult = new CardPanel();
        this.gauge = new SimilarityGauge();
        this.cardPeople = new CardPanel();
        this.lvPeople = new DarkListView();
        this.pnlPeopleButtons = new System.Windows.Forms.Panel();
        this.btnDeletePerson = new ModernButton();
        this.btnOpenFolder = new ModernButton();
        this.pnlStatus = new System.Windows.Forms.Panel();
        this.lblStatus = new System.Windows.Forms.Label();
        this.lblFaceCount = new System.Windows.Forms.Label();
        this.camTimer = new System.Windows.Forms.Timer(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.trackThreshold)).BeginInit();
        this.pnlSidebar.SuspendLayout();
        this.cardHistory.SuspendLayout();
        this.cardResult.SuspendLayout();
        this.cardPeople.SuspendLayout();
        this.pnlPeopleButtons.SuspendLayout();
        this.pnlStatus.SuspendLayout();
        this.SuspendLayout();
        //
        // pnlSidebar
        //
        this.pnlSidebar.BackColor = Theme.Sidebar;
        this.pnlSidebar.Controls.Add(this.lblBrand);
        this.pnlSidebar.Controls.Add(this.lblBrandSub);
        this.pnlSidebar.Controls.Add(this.lblSource);
        this.pnlSidebar.Controls.Add(this.btnCamera);
        this.pnlSidebar.Controls.Add(this.btnOpenImage);
        this.pnlSidebar.Controls.Add(this.btnSnapshot);
        this.pnlSidebar.Controls.Add(this.lblEnroll);
        this.pnlSidebar.Controls.Add(this.txtPerson);
        this.pnlSidebar.Controls.Add(this.btnAddSample);
        this.pnlSidebar.Controls.Add(this.lblModel);
        this.pnlSidebar.Controls.Add(this.btnTrain);
        this.pnlSidebar.Controls.Add(this.lblModelState);
        this.pnlSidebar.Controls.Add(this.lblFooter);
        this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
        this.pnlSidebar.Name = "pnlSidebar";
        this.pnlSidebar.Size = new System.Drawing.Size(250, 760);
        this.pnlSidebar.TabIndex = 0;
        //
        // lblBrand
        //
        this.lblBrand.AutoSize = true;
        this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 19F);
        this.lblBrand.ForeColor = Theme.Text;
        this.lblBrand.Location = new System.Drawing.Point(20, 20);
        this.lblBrand.Name = "lblBrand";
        this.lblBrand.Text = "FaceVision";
        //
        // lblBrandSub
        //
        this.lblBrandSub.AutoSize = true;
        this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblBrandSub.ForeColor = Theme.Muted;
        this.lblBrandSub.Location = new System.Drawing.Point(23, 58);
        this.lblBrandSub.Name = "lblBrandSub";
        this.lblBrandSub.Text = "OpenCV · LBPH yüz tanıma";
        //
        // lblSource
        //
        this.lblSource.AutoSize = true;
        this.lblSource.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
        this.lblSource.ForeColor = Theme.Muted;
        this.lblSource.Location = new System.Drawing.Point(22, 104);
        this.lblSource.Name = "lblSource";
        this.lblSource.Text = "GÖRÜNTÜ KAYNAĞI";
        //
        // btnCamera
        //
        this.btnCamera.FillColor = Theme.Teal;
        this.btnCamera.Icon = "";
        this.btnCamera.Location = new System.Drawing.Point(20, 128);
        this.btnCamera.Name = "btnCamera";
        this.btnCamera.Size = new System.Drawing.Size(210, 42);
        this.btnCamera.TabIndex = 1;
        this.btnCamera.Text = "Kamerayı Başlat";
        this.btnCamera.Click += new System.EventHandler(this.btnCamera_Click);
        //
        // btnOpenImage
        //
        this.btnOpenImage.Icon = "";
        this.btnOpenImage.Location = new System.Drawing.Point(20, 178);
        this.btnOpenImage.Name = "btnOpenImage";
        this.btnOpenImage.Size = new System.Drawing.Size(210, 42);
        this.btnOpenImage.TabIndex = 2;
        this.btnOpenImage.Text = "Fotoğraf Aç";
        this.btnOpenImage.Click += new System.EventHandler(this.btnOpenImage_Click);
        //
        // btnSnapshot
        //
        this.btnSnapshot.Icon = "";
        this.btnSnapshot.Location = new System.Drawing.Point(20, 228);
        this.btnSnapshot.Name = "btnSnapshot";
        this.btnSnapshot.Size = new System.Drawing.Size(210, 42);
        this.btnSnapshot.TabIndex = 3;
        this.btnSnapshot.Text = "Sonucu Kaydet";
        this.btnSnapshot.Click += new System.EventHandler(this.btnSnapshot_Click);
        //
        // lblEnroll
        //
        this.lblEnroll.AutoSize = true;
        this.lblEnroll.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
        this.lblEnroll.ForeColor = Theme.Muted;
        this.lblEnroll.Location = new System.Drawing.Point(22, 294);
        this.lblEnroll.Name = "lblEnroll";
        this.lblEnroll.Text = "KİŞİ KAYDI";
        //
        // txtPerson
        //
        this.txtPerson.BackColor = Theme.SurfaceAlt;
        this.txtPerson.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPerson.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.txtPerson.ForeColor = Theme.Text;
        this.txtPerson.Location = new System.Drawing.Point(20, 318);
        this.txtPerson.Name = "txtPerson";
        this.txtPerson.PlaceholderText = "Kişi adı (ör. Elif)";
        this.txtPerson.Size = new System.Drawing.Size(210, 27);
        this.txtPerson.TabIndex = 4;
        //
        // btnAddSample
        //
        this.btnAddSample.FillColor = Theme.Violet;
        this.btnAddSample.Icon = "";
        this.btnAddSample.Location = new System.Drawing.Point(20, 356);
        this.btnAddSample.Name = "btnAddSample";
        this.btnAddSample.Size = new System.Drawing.Size(210, 42);
        this.btnAddSample.TabIndex = 5;
        this.btnAddSample.Text = "Yüzü Örnek Ekle";
        this.btnAddSample.Click += new System.EventHandler(this.btnAddSample_Click);
        //
        // lblModel
        //
        this.lblModel.AutoSize = true;
        this.lblModel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
        this.lblModel.ForeColor = Theme.Muted;
        this.lblModel.Location = new System.Drawing.Point(22, 424);
        this.lblModel.Name = "lblModel";
        this.lblModel.Text = "MODEL";
        //
        // btnTrain
        //
        this.btnTrain.FillColor = Theme.Indigo;
        this.btnTrain.Icon = "";
        this.btnTrain.Location = new System.Drawing.Point(20, 448);
        this.btnTrain.Name = "btnTrain";
        this.btnTrain.Size = new System.Drawing.Size(210, 42);
        this.btnTrain.TabIndex = 6;
        this.btnTrain.Text = "Modeli Eğit";
        this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
        //
        // lblModelState
        //
        this.lblModelState.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblModelState.ForeColor = Theme.Muted;
        this.lblModelState.Location = new System.Drawing.Point(22, 498);
        this.lblModelState.Name = "lblModelState";
        this.lblModelState.Size = new System.Drawing.Size(210, 40);
        this.lblModelState.Text = "Model henüz eğitilmedi";
        //
        // lblFooter
        //
        this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8F);
        this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(96, 104, 125);
        this.lblFooter.Location = new System.Drawing.Point(22, 676);
        this.lblFooter.Name = "lblFooter";
        this.lblFooter.Size = new System.Drawing.Size(210, 48);
        this.lblFooter.Text = "Yalnızca gönüllü ve yerel örneklerle, ders kapsamında kullanılmalıdır.";
        //
        // pictureBox
        //
        this.pictureBox.BackColor = System.Drawing.Color.FromArgb(9, 11, 16);
        this.pictureBox.Location = new System.Drawing.Point(270, 20);
        this.pictureBox.Name = "pictureBox";
        this.pictureBox.Size = new System.Drawing.Size(640, 470);
        this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pictureBox.TabIndex = 10;
        this.pictureBox.TabStop = false;
        this.pictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox_Paint);
        //
        // chkBlur
        //
        this.chkBlur.AutoSize = true;
        this.chkBlur.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.chkBlur.ForeColor = Theme.Text;
        this.chkBlur.Location = new System.Drawing.Point(272, 506);
        this.chkBlur.Name = "chkBlur";
        this.chkBlur.TabIndex = 11;
        this.chkBlur.Text = "Tanınmayan yüzleri bulanıklaştır (gizlilik)";
        this.chkBlur.CheckedChanged += new System.EventHandler(this.chkBlur_CheckedChanged);
        //
        // btnSaveFaces
        //
        this.btnSaveFaces.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnSaveFaces.Icon = "";
        this.btnSaveFaces.Location = new System.Drawing.Point(740, 500);
        this.btnSaveFaces.Name = "btnSaveFaces";
        this.btnSaveFaces.Size = new System.Drawing.Size(170, 34);
        this.btnSaveFaces.TabIndex = 12;
        this.btnSaveFaces.Text = "Yüzleri Ayrı Kaydet";
        this.btnSaveFaces.Click += new System.EventHandler(this.btnSaveFaces_Click);
        //
        // lblThreshold
        //
        this.lblThreshold.AutoSize = true;
        this.lblThreshold.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
        this.lblThreshold.ForeColor = Theme.Text;
        this.lblThreshold.Location = new System.Drawing.Point(272, 552);
        this.lblThreshold.Name = "lblThreshold";
        this.lblThreshold.Text = "Tanıma eşiği: %50";
        //
        // trackThreshold
        //
        this.trackThreshold.AutoSize = false;
        this.trackThreshold.BackColor = Theme.Background;
        this.trackThreshold.LargeChange = 10;
        this.trackThreshold.Location = new System.Drawing.Point(420, 546);
        this.trackThreshold.Maximum = 90;
        this.trackThreshold.Minimum = 30;
        this.trackThreshold.Name = "trackThreshold";
        this.trackThreshold.Size = new System.Drawing.Size(260, 32);
        this.trackThreshold.SmallChange = 5;
        this.trackThreshold.TabIndex = 13;
        this.trackThreshold.TickFrequency = 10;
        this.trackThreshold.Value = 50;
        this.trackThreshold.Scroll += new System.EventHandler(this.trackThreshold_Scroll);
        //
        // lblThresholdHint
        //
        this.lblThresholdHint.AutoSize = true;
        this.lblThresholdHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblThresholdHint.ForeColor = Theme.Muted;
        this.lblThresholdHint.Location = new System.Drawing.Point(690, 553);
        this.lblThresholdHint.Name = "lblThresholdHint";
        this.lblThresholdHint.Text = "yüksek değer = daha seçici";
        //
        // cardHistory
        //
        this.cardHistory.Controls.Add(this.lvHistory);
        this.cardHistory.Location = new System.Drawing.Point(270, 592);
        this.cardHistory.Name = "cardHistory";
        this.cardHistory.Size = new System.Drawing.Size(640, 128);
        this.cardHistory.TabIndex = 14;
        this.cardHistory.Title = "Tanıma geçmişi";
        //
        // lvHistory
        //
        this.lvHistory.Columns.Add("Saat", 80);
        this.lvHistory.Columns.Add("Kişi", 170);
        this.lvHistory.Columns.Add("Benzerlik", 100);
        this.lvHistory.Columns.Add("Kaynak", 200);
        this.lvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lvHistory.Name = "lvHistory";
        this.lvHistory.TabIndex = 0;
        //
        // cardResult
        //
        this.cardResult.Controls.Add(this.gauge);
        this.cardResult.Location = new System.Drawing.Point(930, 20);
        this.cardResult.Name = "cardResult";
        this.cardResult.Size = new System.Drawing.Size(290, 330);
        this.cardResult.TabIndex = 20;
        this.cardResult.Title = "Tanıma sonucu";
        //
        // gauge
        //
        this.gauge.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gauge.Name = "gauge";
        this.gauge.TabIndex = 0;
        //
        // cardPeople
        //
        this.cardPeople.Controls.Add(this.lvPeople);
        this.cardPeople.Controls.Add(this.pnlPeopleButtons);
        this.cardPeople.Location = new System.Drawing.Point(930, 366);
        this.cardPeople.Name = "cardPeople";
        this.cardPeople.Size = new System.Drawing.Size(290, 354);
        this.cardPeople.TabIndex = 21;
        this.cardPeople.Title = "Kayıtlı kişiler";
        //
        // lvPeople
        //
        this.lvPeople.Columns.Add("Ad", 160);
        this.lvPeople.Columns.Add("Örnek", 80);
        this.lvPeople.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lvPeople.Name = "lvPeople";
        this.lvPeople.TabIndex = 0;
        //
        // pnlPeopleButtons
        //
        this.pnlPeopleButtons.BackColor = Theme.Surface;
        this.pnlPeopleButtons.Controls.Add(this.btnDeletePerson);
        this.pnlPeopleButtons.Controls.Add(this.btnOpenFolder);
        this.pnlPeopleButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlPeopleButtons.Name = "pnlPeopleButtons";
        this.pnlPeopleButtons.Size = new System.Drawing.Size(258, 46);
        this.pnlPeopleButtons.TabIndex = 1;
        //
        // btnDeletePerson
        //
        this.btnDeletePerson.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnDeletePerson.Icon = "";
        this.btnDeletePerson.Location = new System.Drawing.Point(0, 10);
        this.btnDeletePerson.Name = "btnDeletePerson";
        this.btnDeletePerson.Size = new System.Drawing.Size(124, 36);
        this.btnDeletePerson.TabIndex = 0;
        this.btnDeletePerson.Text = "Sil";
        this.btnDeletePerson.Click += new System.EventHandler(this.btnDeletePerson_Click);
        //
        // btnOpenFolder
        //
        this.btnOpenFolder.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnOpenFolder.Icon = "";
        this.btnOpenFolder.Location = new System.Drawing.Point(134, 10);
        this.btnOpenFolder.Name = "btnOpenFolder";
        this.btnOpenFolder.Size = new System.Drawing.Size(124, 36);
        this.btnOpenFolder.TabIndex = 1;
        this.btnOpenFolder.Text = "Klasör";
        this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
        //
        // pnlStatus
        //
        this.pnlStatus.BackColor = Theme.Sidebar;
        this.pnlStatus.Controls.Add(this.lblStatus);
        this.pnlStatus.Controls.Add(this.lblFaceCount);
        this.pnlStatus.Location = new System.Drawing.Point(250, 730);
        this.pnlStatus.Name = "pnlStatus";
        this.pnlStatus.Size = new System.Drawing.Size(990, 30);
        this.pnlStatus.TabIndex = 30;
        //
        // lblStatus
        //
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblStatus.ForeColor = Theme.Muted;
        this.lblStatus.Location = new System.Drawing.Point(20, 0);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(760, 30);
        this.lblStatus.Text = "Hazır";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblFaceCount
        //
        this.lblFaceCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.lblFaceCount.ForeColor = Theme.Text;
        this.lblFaceCount.Location = new System.Drawing.Point(790, 0);
        this.lblFaceCount.Name = "lblFaceCount";
        this.lblFaceCount.Size = new System.Drawing.Size(180, 30);
        this.lblFaceCount.Text = "Yüz: 0";
        this.lblFaceCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // camTimer
        //
        this.camTimer.Interval = 66; // ~15 FPS
        this.camTimer.Tick += new System.EventHandler(this.camTimer_Tick);
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = Theme.Background;
        this.ClientSize = new System.Drawing.Size(1240, 760);
        this.Controls.Add(this.pnlSidebar);
        this.Controls.Add(this.pictureBox);
        this.Controls.Add(this.chkBlur);
        this.Controls.Add(this.btnSaveFaces);
        this.Controls.Add(this.lblThreshold);
        this.Controls.Add(this.trackThreshold);
        this.Controls.Add(this.lblThresholdHint);
        this.Controls.Add(this.cardHistory);
        this.Controls.Add(this.cardResult);
        this.Controls.Add(this.cardPeople);
        this.Controls.Add(this.pnlStatus);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.ForeColor = Theme.Text;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · FaceVision — OpenCV ile Yüz Algılama ve Tanıma";
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.trackThreshold)).EndInit();
        this.pnlSidebar.ResumeLayout(false);
        this.pnlSidebar.PerformLayout();
        this.cardHistory.ResumeLayout(false);
        this.cardResult.ResumeLayout(false);
        this.cardPeople.ResumeLayout(false);
        this.pnlPeopleButtons.ResumeLayout(false);
        this.pnlStatus.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
