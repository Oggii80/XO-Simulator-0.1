namespace XO_Simulator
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
            budgetLabel = new Label();
            rations = new Label();
            fuel = new Label();
            munitions = new Label();
            medicalSupplies = new Label();
            maintenanceEquipment = new Label();
            purchaseRations = new Button();
            purchaseFuel = new Button();
            purchaseMunitions = new Button();
            purchaseMedicalSupplies = new Button();
            purchaseMaintenanceEquipment = new Button();
            endDay = new Button();
            date = new Label();
            SuspendLayout();
            // 
            // budgetLabel
            // 
            budgetLabel.AutoSize = true;
            budgetLabel.Location = new Point(458, 49);
            budgetLabel.Name = "budgetLabel";
            budgetLabel.Size = new Size(48, 15);
            budgetLabel.TabIndex = 1;
            budgetLabel.Text = "Budget:";
            // 
            // rations
            // 
            rations.AutoSize = true;
            rations.Location = new Point(68, 49);
            rations.Name = "rations";
            rations.Size = new Size(49, 15);
            rations.TabIndex = 2;
            rations.Text = "Rations:";
            // 
            // fuel
            // 
            fuel.AutoSize = true;
            fuel.Location = new Point(68, 64);
            fuel.Name = "fuel";
            fuel.Size = new Size(32, 15);
            fuel.TabIndex = 4;
            fuel.Text = "Fuel:";
            // 
            // munitions
            // 
            munitions.AutoSize = true;
            munitions.Location = new Point(68, 79);
            munitions.Name = "munitions";
            munitions.Size = new Size(64, 15);
            munitions.TabIndex = 5;
            munitions.Text = "Munitions:";
            // 
            // medicalSupplies
            // 
            medicalSupplies.AutoSize = true;
            medicalSupplies.Location = new Point(68, 94);
            medicalSupplies.Name = "medicalSupplies";
            medicalSupplies.Size = new Size(99, 15);
            medicalSupplies.TabIndex = 6;
            medicalSupplies.Text = "Medical Supplies:";
            // 
            // maintenanceEquipment
            // 
            maintenanceEquipment.AutoSize = true;
            maintenanceEquipment.Location = new Point(68, 109);
            maintenanceEquipment.Name = "maintenanceEquipment";
            maintenanceEquipment.Size = new Size(140, 15);
            maintenanceEquipment.TabIndex = 7;
            maintenanceEquipment.Text = "Maintenance Equipment:";
            // 
            // purchaseRations
            // 
            purchaseRations.Location = new Point(68, 178);
            purchaseRations.Name = "purchaseRations";
            purchaseRations.Size = new Size(197, 23);
            purchaseRations.TabIndex = 8;
            purchaseRations.Text = "Purchase Rations";
            purchaseRations.UseVisualStyleBackColor = true;
            purchaseRations.Click += purchaseRations_Click;
            // 
            // purchaseFuel
            // 
            purchaseFuel.Location = new Point(68, 207);
            purchaseFuel.Name = "purchaseFuel";
            purchaseFuel.Size = new Size(197, 23);
            purchaseFuel.TabIndex = 9;
            purchaseFuel.Text = "Purchase Fuel";
            purchaseFuel.UseVisualStyleBackColor = true;
            purchaseFuel.Click += purchaseFuel_Click;
            // 
            // purchaseMunitions
            // 
            purchaseMunitions.Location = new Point(68, 236);
            purchaseMunitions.Name = "purchaseMunitions";
            purchaseMunitions.Size = new Size(197, 23);
            purchaseMunitions.TabIndex = 10;
            purchaseMunitions.Text = "Purchase Munitions";
            purchaseMunitions.UseVisualStyleBackColor = true;
            purchaseMunitions.Click += purchaseMunitions_Click;
            // 
            // purchaseMedicalSupplies
            // 
            purchaseMedicalSupplies.Location = new Point(68, 265);
            purchaseMedicalSupplies.Name = "purchaseMedicalSupplies";
            purchaseMedicalSupplies.Size = new Size(197, 23);
            purchaseMedicalSupplies.TabIndex = 11;
            purchaseMedicalSupplies.Text = "Purchase Medical Supplies";
            purchaseMedicalSupplies.UseVisualStyleBackColor = true;
            purchaseMedicalSupplies.Click += purchaseMedicalSupplies_Click;
            // 
            // purchaseMaintenanceEquipment
            // 
            purchaseMaintenanceEquipment.Location = new Point(68, 294);
            purchaseMaintenanceEquipment.Name = "purchaseMaintenanceEquipment";
            purchaseMaintenanceEquipment.Size = new Size(197, 23);
            purchaseMaintenanceEquipment.TabIndex = 12;
            purchaseMaintenanceEquipment.Text = "Purchase Maintenance Equipment";
            purchaseMaintenanceEquipment.UseVisualStyleBackColor = true;
            purchaseMaintenanceEquipment.Click += purchaseMaintenanceEquipment_Click;
            // 
            // endDay
            // 
            endDay.Location = new Point(279, 351);
            endDay.Name = "endDay";
            endDay.Size = new Size(184, 23);
            endDay.TabIndex = 13;
            endDay.Text = "Complete Tasks and End Day";
            endDay.UseVisualStyleBackColor = true;
            endDay.Click += endDay_Click;
            // 
            // date
            // 
            date.AutoSize = true;
            date.Location = new Point(458, 64);
            date.Name = "date";
            date.Size = new Size(30, 15);
            date.TabIndex = 14;
            date.Text = "Day:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(date);
            Controls.Add(endDay);
            Controls.Add(purchaseMaintenanceEquipment);
            Controls.Add(purchaseMedicalSupplies);
            Controls.Add(purchaseMunitions);
            Controls.Add(purchaseFuel);
            Controls.Add(purchaseRations);
            Controls.Add(maintenanceEquipment);
            Controls.Add(medicalSupplies);
            Controls.Add(munitions);
            Controls.Add(fuel);
            Controls.Add(rations);
            Controls.Add(budgetLabel);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label budgetLabel;
        private Label rations;
        private Label fuel;
        private Label munitions;
        private Label medicalSupplies;
        private Label maintenanceEquipment;
        private Button purchaseRations;
        private Button purchaseFuel;
        private Button purchaseMunitions;
        private Button purchaseMedicalSupplies;
        private Button purchaseMaintenanceEquipment;
        private Button endDay;
        private Label date;
    }
}
