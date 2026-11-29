namespace YMH219_FaceRecognition;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.PictureBox pictureBox;
    private System.Windows.Forms.Button btnStartCam;
    private System.Windows.Forms.Button btnStopCam;
    private System.Windows.Forms.Button btnSelectImage;
    private System.Windows.Forms.Label lblPerson;
    private System.Windows.Forms.TextBox txtPerson;
    private System.Windows.Forms.Button btnAddSample;
    private System.Windows.Forms.Button btnTrain;
    private System.Windows.Forms.Button btnSaveFaces;
    private System.Windows.Forms.Label lblResult;
    private System.Windows.Forms.Label lblStatus;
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
        this.pictureBox = new System.Windows.Forms.PictureBox();
        this.btnStartCam = new System.Windows.Forms.Button();
        this.btnStopCam = new System.Windows.Forms.Button();
        this.btnSelectImage = new System.Windows.Forms.Button();
        this.lblPerson = new System.Windows.Forms.Label();
        this.txtPerson = new System.Windows.Forms.TextBox();
        this.btnAddSample = new System.Windows.Forms.Button();
        this.btnTrain = new System.Windows.Forms.Button();
        this.btnSaveFaces = new System.Windows.Forms.Button();
        this.lblResult = new System.Windows.Forms.Label();
        this.lblStatus = new System.Windows.Forms.Label();
        this.camTimer = new System.Windows.Forms.Timer(this.components);
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
        this.SuspendLayout();
        //
        // pictureBox
        //
        this.pictureBox.BackColor = System.Drawing.Color.Black;
        this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pictureBox.Location = new System.Drawing.Point(12, 12);
        this.pictureBox.Name = "pictureBox";
        this.pictureBox.Size = new System.Drawing.Size(560, 480);
        this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pictureBox.TabIndex = 0;
        this.pictureBox.TabStop = false;
        //
        // btnStartCam
        //
        this.btnStartCam.Location = new System.Drawing.Point(584, 12);
        this.btnStartCam.Name = "btnStartCam";
        this.btnStartCam.Size = new System.Drawing.Size(210, 32);
        this.btnStartCam.TabIndex = 1;
        this.btnStartCam.Text = "Kamera Başlat";
        this.btnStartCam.UseVisualStyleBackColor = true;
        this.btnStartCam.Click += new System.EventHandler(this.btnStartCam_Click);
        //
        // btnStopCam
        //
        this.btnStopCam.Enabled = false;
        this.btnStopCam.Location = new System.Drawing.Point(584, 50);
        this.btnStopCam.Name = "btnStopCam";
        this.btnStopCam.Size = new System.Drawing.Size(210, 32);
        this.btnStopCam.TabIndex = 2;
        this.btnStopCam.Text = "Kamera Durdur";
        this.btnStopCam.UseVisualStyleBackColor = true;
        this.btnStopCam.Click += new System.EventHandler(this.btnStopCam_Click);
        //
        // btnSelectImage
        //
        this.btnSelectImage.Location = new System.Drawing.Point(584, 88);
        this.btnSelectImage.Name = "btnSelectImage";
        this.btnSelectImage.Size = new System.Drawing.Size(210, 32);
        this.btnSelectImage.TabIndex = 3;
        this.btnSelectImage.Text = "Görüntü Seç (dosyadan)";
        this.btnSelectImage.UseVisualStyleBackColor = true;
        this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);
        //
        // lblPerson
        //
        this.lblPerson.Location = new System.Drawing.Point(584, 136);
        this.lblPerson.Name = "lblPerson";
        this.lblPerson.Size = new System.Drawing.Size(210, 18);
        this.lblPerson.TabIndex = 4;
        this.lblPerson.Text = "Kişi adı (örnek ekleme için):";
        //
        // txtPerson
        //
        this.txtPerson.Location = new System.Drawing.Point(584, 156);
        this.txtPerson.Name = "txtPerson";
        this.txtPerson.Size = new System.Drawing.Size(210, 23);
        this.txtPerson.TabIndex = 5;
        //
        // btnAddSample
        //
        this.btnAddSample.Location = new System.Drawing.Point(584, 186);
        this.btnAddSample.Name = "btnAddSample";
        this.btnAddSample.Size = new System.Drawing.Size(210, 32);
        this.btnAddSample.TabIndex = 6;
        this.btnAddSample.Text = "Yüzü Örnek Olarak Ekle";
        this.btnAddSample.UseVisualStyleBackColor = true;
        this.btnAddSample.Click += new System.EventHandler(this.btnAddSample_Click);
        //
        // btnTrain
        //
        this.btnTrain.Location = new System.Drawing.Point(584, 224);
        this.btnTrain.Name = "btnTrain";
        this.btnTrain.Size = new System.Drawing.Size(210, 32);
        this.btnTrain.TabIndex = 7;
        this.btnTrain.Text = "Modeli Eğit (veri kümesinden)";
        this.btnTrain.UseVisualStyleBackColor = true;
        this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
        //
        // btnSaveFaces
        //
        this.btnSaveFaces.Location = new System.Drawing.Point(584, 262);
        this.btnSaveFaces.Name = "btnSaveFaces";
        this.btnSaveFaces.Size = new System.Drawing.Size(210, 32);
        this.btnSaveFaces.TabIndex = 8;
        this.btnSaveFaces.Text = "Algılanan Yüzleri Kaydet";
        this.btnSaveFaces.UseVisualStyleBackColor = true;
        this.btnSaveFaces.Click += new System.EventHandler(this.btnSaveFaces_Click);
        //
        // lblResult
        //
        this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblResult.Font = new System.Drawing.Font("Consolas", 9.5F);
        this.lblResult.Location = new System.Drawing.Point(584, 304);
        this.lblResult.Name = "lblResult";
        this.lblResult.Padding = new System.Windows.Forms.Padding(6);
        this.lblResult.Size = new System.Drawing.Size(210, 188);
        this.lblResult.TabIndex = 9;
        this.lblResult.Text = "Sonuç bekleniyor...";
        //
        // lblStatus
        //
        this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblStatus.Location = new System.Drawing.Point(12, 500);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.lblStatus.Size = new System.Drawing.Size(782, 46);
        this.lblStatus.TabIndex = 10;
        this.lblStatus.Text = "Hazır";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
        this.ClientSize = new System.Drawing.Size(806, 558);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.lblResult);
        this.Controls.Add(this.btnSaveFaces);
        this.Controls.Add(this.btnTrain);
        this.Controls.Add(this.btnAddSample);
        this.Controls.Add(this.txtPerson);
        this.Controls.Add(this.lblPerson);
        this.Controls.Add(this.btnSelectImage);
        this.Controls.Add(this.btnStopCam);
        this.Controls.Add(this.btnStartCam);
        this.Controls.Add(this.pictureBox);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · OpenCV ile Yüz Algılama ve Tanıma";
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
