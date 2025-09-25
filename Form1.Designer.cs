namespace Depreciacion
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.infoactDataSet = new Depreciacion.infoactDataSet();
            this.activoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.activoTableAdapter = new Depreciacion.infoactDataSetTableAdapters.activoTableAdapter();
            this.tableAdapterManager = new Depreciacion.infoactDataSetTableAdapters.TableAdapterManager();
            this.activoBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.infoactDataSet1 = new Depreciacion.infoactDataSet1();
            this.activoTableAdapter1 = new Depreciacion.infoactDataSet1TableAdapters.activoTableAdapter();
            this.dPCCDataSet1 = new Depreciacion.DPCCDataSet1();
            this.aCTIVOSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.aCTIVOSTableAdapter = new Depreciacion.DPCCDataSet1TableAdapters.ACTIVOSTableAdapter();
            this.tableAdapterManager1 = new Depreciacion.DPCCDataSet1TableAdapters.TableAdapterManager();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.dPCCDataSet2 = new Depreciacion.DPCCDataSet2();
            this.aCTIVOSBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.aCTIVOSTableAdapter1 = new Depreciacion.DPCCDataSet2TableAdapters.ACTIVOSTableAdapter();
            this.tableAdapterManager2 = new Depreciacion.DPCCDataSet2TableAdapters.TableAdapterManager();
            this.aCTIVOSDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.infoactDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.activoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.activoBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.infoactDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(657, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(39, 35);
            this.button1.TabIndex = 0;
            this.button1.Text = "+";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button2.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(413, 331);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(134, 38);
            this.button2.TabIndex = 27;
            this.button2.Text = "Editar";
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
            // activoBindingSource1
            // 
            this.activoBindingSource1.DataMember = "activo";
            this.activoBindingSource1.DataSource = this.infoactDataSet1;
            // 
            // infoactDataSet1
            // 
            this.infoactDataSet1.DataSetName = "infoactDataSet1";
            this.infoactDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // activoTableAdapter1
            // 
            this.activoTableAdapter1.ClearBeforeFill = true;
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
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button3.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Black;
            this.button3.Location = new System.Drawing.Point(562, 331);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(134, 38);
            this.button3.TabIndex = 28;
            this.button3.Text = "Eliminar";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button4.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Black;
            this.button4.Location = new System.Drawing.Point(261, 331);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(134, 38);
            this.button4.TabIndex = 29;
            this.button4.Text = "Depreciación";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // dPCCDataSet2
            // 
            this.dPCCDataSet2.DataSetName = "DPCCDataSet2";
            this.dPCCDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // aCTIVOSBindingSource1
            // 
            this.aCTIVOSBindingSource1.DataMember = "ACTIVOS";
            this.aCTIVOSBindingSource1.DataSource = this.dPCCDataSet2;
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
            // aCTIVOSDataGridView
            // 
            this.aCTIVOSDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.aCTIVOSDataGridView.AutoGenerateColumns = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.aCTIVOSDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.aCTIVOSDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.aCTIVOSDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9});
            this.aCTIVOSDataGridView.DataSource = this.aCTIVOSBindingSource1;
            this.aCTIVOSDataGridView.Location = new System.Drawing.Point(12, 77);
            this.aCTIVOSDataGridView.Name = "aCTIVOSDataGridView";
            this.aCTIVOSDataGridView.Size = new System.Drawing.Size(684, 230);
            this.aCTIVOSDataGridView.TabIndex = 29;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Nombre";
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewTextBoxColumn1.HeaderText = "Nombre";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 210;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Tipo_Activo";
            this.dataGridViewTextBoxColumn2.HeaderText = "Tipo de Activo";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 150;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Fecha_Ad";
            this.dataGridViewTextBoxColumn3.HeaderText = "Fecha de Adquisición";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 180;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Valor";
            this.dataGridViewTextBoxColumn4.HeaderText = "Valor";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 120;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Vida_Util";
            this.dataGridViewTextBoxColumn5.HeaderText = "Vida Útil";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 90;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Valor_Res";
            this.dataGridViewTextBoxColumn6.HeaderText = "Valor Residual";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 160;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Ubicacion";
            this.dataGridViewTextBoxColumn7.HeaderText = "Ubicación";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Width = 150;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Comentarios";
            this.dataGridViewTextBoxColumn8.HeaderText = "Comentarios";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.Width = 180;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "IdActivo";
            this.dataGridViewTextBoxColumn9.HeaderText = "ID";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 58;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(708, 381);
            this.Controls.Add(this.aCTIVOSDataGridView);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.infoactDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.activoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.activoBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.infoactDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dPCCDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCTIVOSDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private infoactDataSet infoactDataSet;
        private System.Windows.Forms.BindingSource activoBindingSource;
        private infoactDataSetTableAdapters.activoTableAdapter activoTableAdapter;
        private infoactDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private infoactDataSet1 infoactDataSet1;
        private System.Windows.Forms.BindingSource activoBindingSource1;
        private infoactDataSet1TableAdapters.activoTableAdapter activoTableAdapter1;
        private DPCCDataSet1 dPCCDataSet1;
        private System.Windows.Forms.BindingSource aCTIVOSBindingSource;
        private DPCCDataSet1TableAdapters.ACTIVOSTableAdapter aCTIVOSTableAdapter;
        private DPCCDataSet1TableAdapters.TableAdapterManager tableAdapterManager1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private DPCCDataSet2 dPCCDataSet2;
        private System.Windows.Forms.BindingSource aCTIVOSBindingSource1;
        private DPCCDataSet2TableAdapters.ACTIVOSTableAdapter aCTIVOSTableAdapter1;
        private DPCCDataSet2TableAdapters.TableAdapterManager tableAdapterManager2;
        private System.Windows.Forms.DataGridView aCTIVOSDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
    }
}

