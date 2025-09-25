namespace Depreciacion
{
    partial class Informacion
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
            System.Windows.Forms.Label nombreLabel;
            System.Windows.Forms.Label tipo_ActivoLabel;
            System.Windows.Forms.Label fecha_AdLabel;
            System.Windows.Forms.Label valorLabel;
            System.Windows.Forms.Label vida_UtilLabel;
            System.Windows.Forms.Label ubicacionLabel;
            System.Windows.Forms.Label comentariosLabel;
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.infoactDataSet = new Depreciacion.infoactDataSet();
            this.activoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.activoTableAdapter = new Depreciacion.infoactDataSetTableAdapters.activoTableAdapter();
            this.tableAdapterManager = new Depreciacion.infoactDataSetTableAdapters.TableAdapterManager();
            this.dPCCDataSet1 = new Depreciacion.DPCCDataSet1();
            this.aCTIVOSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.aCTIVOSTableAdapter = new Depreciacion.DPCCDataSet1TableAdapters.ACTIVOSTableAdapter();
            this.tableAdapterManager1 = new Depreciacion.DPCCDataSet1TableAdapters.TableAdapterManager();
            this.dPCCDataSet = new Depreciacion.DPCCDataSet();
            this.aCTIVOSBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.dPCCDataSet2 = new Depreciacion.DPCCDataSet2();
            this.aCTIVOSBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.aCTIVOSTableAdapter1 = new Depreciacion.DPCCDataSet2TableAdapters.ACTIVOSTableAdapter();
            this.tableAdapterManager2 = new Depreciacion.DPCCDataSet2TableAdapters.TableAdapterManager();
            this.nombreTextBox = new System.Windows.Forms.TextBox();
            this.tipo_ActivoTextBox = new System.Windows.Forms.TextBox();
            this.fecha_AdDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.valorTextBox = new System.Windows.Forms.TextBox();
            this.vida_UtilTextBox = new System.Windows.Forms.TextBox();
            this.ubicacionTextBox = new System.Windows.Forms.TextBox();
            this.comentariosTextBox = new System.Windows.Forms.TextBox();
            nombreLabel = new System.Windows.Forms.Label();
            tipo_ActivoLabel = new System.Windows.Forms.Label();
            fecha_AdLabel = new System.Windows.Forms.Label();
            valorLabel = new System.Windows.Forms.Label();
            vida_UtilLabel = new System.Windows.Forms.Label();
            ubicacionLabel = new System.Windows.Forms.Label();
            comentariosLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.infoactDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.activoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource2)).BeginInit();
            this.SuspendLayout();
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            nombreLabel.ForeColor = System.Drawing.Color.Black;
            nombreLabel.Location = new System.Drawing.Point(43, 83);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new System.Drawing.Size(71, 18);
            nombreLabel.TabIndex = 28;
            nombreLabel.Text = "Nombre:";
            // 
            // tipo_ActivoLabel
            // 
            tipo_ActivoLabel.AutoSize = true;
            tipo_ActivoLabel.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            tipo_ActivoLabel.ForeColor = System.Drawing.Color.Black;
            tipo_ActivoLabel.Location = new System.Drawing.Point(43, 109);
            tipo_ActivoLabel.Name = "tipo_ActivoLabel";
            tipo_ActivoLabel.Size = new System.Drawing.Size(94, 18);
            tipo_ActivoLabel.TabIndex = 30;
            tipo_ActivoLabel.Text = "Tipo Activo:";
            // 
            // fecha_AdLabel
            // 
            fecha_AdLabel.AutoSize = true;
            fecha_AdLabel.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fecha_AdLabel.ForeColor = System.Drawing.Color.Black;
            fecha_AdLabel.Location = new System.Drawing.Point(43, 136);
            fecha_AdLabel.Name = "fecha_AdLabel";
            fecha_AdLabel.Size = new System.Drawing.Size(161, 18);
            fecha_AdLabel.TabIndex = 32;
            fecha_AdLabel.Text = "Fecha de Adquisición:";
            // 
            // valorLabel
            // 
            valorLabel.AutoSize = true;
            valorLabel.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            valorLabel.ForeColor = System.Drawing.Color.Black;
            valorLabel.Location = new System.Drawing.Point(43, 161);
            valorLabel.Name = "valorLabel";
            valorLabel.Size = new System.Drawing.Size(51, 18);
            valorLabel.TabIndex = 34;
            valorLabel.Text = "Valor:";
            // 
            // vida_UtilLabel
            // 
            vida_UtilLabel.AutoSize = true;
            vida_UtilLabel.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            vida_UtilLabel.ForeColor = System.Drawing.Color.Black;
            vida_UtilLabel.Location = new System.Drawing.Point(43, 187);
            vida_UtilLabel.Name = "vida_UtilLabel";
            vida_UtilLabel.Size = new System.Drawing.Size(130, 18);
            vida_UtilLabel.TabIndex = 36;
            vida_UtilLabel.Text = "Vida Útil (Años): ";
            // 
            // ubicacionLabel
            // 
            ubicacionLabel.AutoSize = true;
            ubicacionLabel.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            ubicacionLabel.ForeColor = System.Drawing.Color.Black;
            ubicacionLabel.Location = new System.Drawing.Point(43, 213);
            ubicacionLabel.Name = "ubicacionLabel";
            ubicacionLabel.Size = new System.Drawing.Size(81, 18);
            ubicacionLabel.TabIndex = 40;
            ubicacionLabel.Text = "Ubicación:";
            // 
            // comentariosLabel
            // 
            comentariosLabel.AutoSize = true;
            comentariosLabel.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            comentariosLabel.ForeColor = System.Drawing.Color.Black;
            comentariosLabel.Location = new System.Drawing.Point(43, 239);
            comentariosLabel.Name = "comentariosLabel";
            comentariosLabel.Size = new System.Drawing.Size(102, 18);
            comentariosLabel.TabIndex = 42;
            comentariosLabel.Text = "Comentarios:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(126, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Informacion del Activo";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(117, 287);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 37);
            this.button1.TabIndex = 25;
            this.button1.Text = "Agregar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(228, 287);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(113, 37);
            this.button2.TabIndex = 26;
            this.button2.Text = "Modificar";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // infoactDataSet
            // 
            this.infoactDataSet.DataSetName = "infoactDataSet";
            this.infoactDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // activoBindingSource
            // 
            this.activoBindingSource.DataMember = "activo";
            this.activoBindingSource.DataSource = this.infoactDataSet;
            // 
            // activoTableAdapter
            // 
            this.activoTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.activoTableAdapter = this.activoTableAdapter;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = Depreciacion.infoactDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // dPCCDataSet1
            // 
            this.dPCCDataSet1.DataSetName = "DPCCDataSet1";
            this.dPCCDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // aCTIVOSBindingSource
            // 
            this.aCTIVOSBindingSource.DataMember = "ACTIVOS";
            this.aCTIVOSBindingSource.DataSource = this.dPCCDataSet1;
            // 
            // aCTIVOSTableAdapter
            // 
            this.aCTIVOSTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager1
            // 
            this.tableAdapterManager1.ACTIVOSTableAdapter = this.aCTIVOSTableAdapter;
            this.tableAdapterManager1.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager1.UpdateOrder = Depreciacion.DPCCDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // dPCCDataSet
            // 
            this.dPCCDataSet.DataSetName = "DPCCDataSet";
            this.dPCCDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // aCTIVOSBindingSource1
            // 
            this.aCTIVOSBindingSource1.DataSource = this.dPCCDataSet;
            this.aCTIVOSBindingSource1.Position = 0;
            // 
            // dPCCDataSet2
            // 
            this.dPCCDataSet2.DataSetName = "DPCCDataSet2";
            this.dPCCDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // aCTIVOSBindingSource2
            // 
            this.aCTIVOSBindingSource2.DataMember = "ACTIVOS";
            this.aCTIVOSBindingSource2.DataSource = this.dPCCDataSet2;
            // 
            // aCTIVOSTableAdapter1
            // 
            this.aCTIVOSTableAdapter1.ClearBeforeFill = true;
            // 
            // tableAdapterManager2
            // 
            this.tableAdapterManager2.ACTIVOSTableAdapter = this.aCTIVOSTableAdapter1;
            this.tableAdapterManager2.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager2.UpdateOrder = Depreciacion.DPCCDataSet2TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // nombreTextBox
            // 
            this.nombreTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.aCTIVOSBindingSource2, "Nombre", true));
            this.nombreTextBox.Location = new System.Drawing.Point(210, 83);
            this.nombreTextBox.Multiline = true;
            this.nombreTextBox.Name = "nombreTextBox";
            this.nombreTextBox.Size = new System.Drawing.Size(203, 19);
            this.nombreTextBox.TabIndex = 29;
            // 
            // tipo_ActivoTextBox
            // 
            this.tipo_ActivoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.aCTIVOSBindingSource2, "Tipo_Activo", true));
            this.tipo_ActivoTextBox.Location = new System.Drawing.Point(210, 108);
            this.tipo_ActivoTextBox.Multiline = true;
            this.tipo_ActivoTextBox.Name = "tipo_ActivoTextBox";
            this.tipo_ActivoTextBox.Size = new System.Drawing.Size(203, 20);
            this.tipo_ActivoTextBox.TabIndex = 31;
            // 
            // fecha_AdDateTimePicker
            // 
            this.fecha_AdDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.aCTIVOSBindingSource2, "Fecha_Ad", true));
            this.fecha_AdDateTimePicker.Location = new System.Drawing.Point(210, 134);
            this.fecha_AdDateTimePicker.Name = "fecha_AdDateTimePicker";
            this.fecha_AdDateTimePicker.Size = new System.Drawing.Size(203, 20);
            this.fecha_AdDateTimePicker.TabIndex = 33;
            // 
            // valorTextBox
            // 
            this.valorTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.aCTIVOSBindingSource2, "Valor", true));
            this.valorTextBox.Location = new System.Drawing.Point(210, 160);
            this.valorTextBox.Multiline = true;
            this.valorTextBox.Name = "valorTextBox";
            this.valorTextBox.Size = new System.Drawing.Size(203, 20);
            this.valorTextBox.TabIndex = 35;
            // 
            // vida_UtilTextBox
            // 
            this.vida_UtilTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.aCTIVOSBindingSource2, "Vida_Util", true));
            this.vida_UtilTextBox.Location = new System.Drawing.Point(210, 186);
            this.vida_UtilTextBox.Multiline = true;
            this.vida_UtilTextBox.Name = "vida_UtilTextBox";
            this.vida_UtilTextBox.Size = new System.Drawing.Size(203, 20);
            this.vida_UtilTextBox.TabIndex = 37;
            // 
            // ubicacionTextBox
            // 
            this.ubicacionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.aCTIVOSBindingSource2, "Ubicacion", true));
            this.ubicacionTextBox.Location = new System.Drawing.Point(210, 212);
            this.ubicacionTextBox.Multiline = true;
            this.ubicacionTextBox.Name = "ubicacionTextBox";
            this.ubicacionTextBox.Size = new System.Drawing.Size(203, 20);
            this.ubicacionTextBox.TabIndex = 41;
            // 
            // comentariosTextBox
            // 
            this.comentariosTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.aCTIVOSBindingSource2, "Comentarios", true));
            this.comentariosTextBox.Location = new System.Drawing.Point(210, 238);
            this.comentariosTextBox.Multiline = true;
            this.comentariosTextBox.Name = "comentariosTextBox";
            this.comentariosTextBox.Size = new System.Drawing.Size(203, 20);
            this.comentariosTextBox.TabIndex = 43;
            // 
            // Informacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(469, 348);
            this.Controls.Add(nombreLabel);
            this.Controls.Add(this.nombreTextBox);
            this.Controls.Add(tipo_ActivoLabel);
            this.Controls.Add(this.tipo_ActivoTextBox);
            this.Controls.Add(fecha_AdLabel);
            this.Controls.Add(this.fecha_AdDateTimePicker);
            this.Controls.Add(valorLabel);
            this.Controls.Add(this.valorTextBox);
            this.Controls.Add(vida_UtilLabel);
            this.Controls.Add(this.vida_UtilTextBox);
            this.Controls.Add(ubicacionLabel);
            this.Controls.Add(this.ubicacionTextBox);
            this.Controls.Add(comentariosLabel);
            this.Controls.Add(this.comentariosTextBox);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Informacion";
            this.Text = "Informacion del Activo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.infoactDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.activoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private infoactDataSet infoactDataSet;
        private System.Windows.Forms.BindingSource activoBindingSource;
        private infoactDataSetTableAdapters.activoTableAdapter activoTableAdapter;
        private infoactDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private DPCCDataSet1 dPCCDataSet1;
        private System.Windows.Forms.BindingSource aCTIVOSBindingSource;
        private DPCCDataSet1TableAdapters.ACTIVOSTableAdapter aCTIVOSTableAdapter;
        private DPCCDataSet1TableAdapters.TableAdapterManager tableAdapterManager1;
        private DPCCDataSet dPCCDataSet;
        private System.Windows.Forms.BindingSource aCTIVOSBindingSource1;
        private DPCCDataSet2 dPCCDataSet2;
        private System.Windows.Forms.BindingSource aCTIVOSBindingSource2;
        private DPCCDataSet2TableAdapters.ACTIVOSTableAdapter aCTIVOSTableAdapter1;
        private DPCCDataSet2TableAdapters.TableAdapterManager tableAdapterManager2;
        private System.Windows.Forms.TextBox nombreTextBox;
        private System.Windows.Forms.TextBox tipo_ActivoTextBox;
        private System.Windows.Forms.DateTimePicker fecha_AdDateTimePicker;
        private System.Windows.Forms.TextBox valorTextBox;
        private System.Windows.Forms.TextBox vida_UtilTextBox;
        private System.Windows.Forms.TextBox ubicacionTextBox;
        private System.Windows.Forms.TextBox comentariosTextBox;
    }
}