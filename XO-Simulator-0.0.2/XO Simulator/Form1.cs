namespace XO_Simulator
{
    public partial class Form1 : Form
    {
        int day = 1; //initializes the simulator on Day 1
        int budget = 50000; //Gives the player an initial budget of 50,000 of whatever arbitrary currency they wish to use (since no DoD organization is running on just 50K dollars, we're using this as an abstraction
        string[] supplyCat = { "Rations", "Fuel", "Munitions", "Medical Supplies", "Maintenance Equipment" }; //This array won't be modified, but is still necessary so the programmer can visualize what's going on in the readiness status array
                                                                                                              //It'll also be used in conjunction so when a table needs to be displayed, the slot the category is in will match the slot that the status is in.
        float[] readinessStatus = { 0.8F, 0.8F, 0.8F, 0.8F, 0.8F }; //This array holds the percentage of readiness for each of the categories listed in the supply category array.  Another option would have been to code this as a 
                                                                    // double instead of a float, but to be honest, the sole reason I went this route was just to play with the way numbers are formatted in C#, but either one would work just the same
        int[] supplyCost = { 50, 75, 150, 100, 200 }; //this is a placeholder value as we'll be making an array to have different categories cost different amounts.
        string purchaseError = "Unable to Purchase at this Time.";
        bool gameOverFailed = false; //this boolean operator will be used to determine if the player reached a failure state
        bool gameOverSuccess = false; //this boolean operator will be used to determine if the player wins.  Both success and failure are initialized false because, well, it's not game over yet!
        string[] randomEventCard = { "Rats got into the MRE's again.  We'll need to order more.", "The commander wants to convoy out to the range instead of taking a railhead.  We need to plan our fuel accordingly.", "Commander wants us to go back out to the range and recertify EVERY weapons system we have.  Hope we have the ammo to support it.", "The entire Troop got into a brawl, we're going to need additional medical supplies.", "There has been an accident in the Motorpool.  This has depleted our maintenance stocks." };
       
       
        public Form1()
        {
            InitializeComponent();
            date.Text = $"Day: {day}"; //ensures the initial day for the simulation is set.
            budgetLabel.Text = $"Budget: {budget:N0}"; //In order to have at least something displayed from the start, we initialize it here, rather than simply using the properties window in VS22,
                                                       //plus it's just good practice so I know what I'm doing. The 'N' indicates that we are workingwith currency, but since we don't concern ourselves
                                                       //with cents, we set it as N0 to indicate there are no decimal places.
            rations.Text = $"{supplyCat[0]}: {readinessStatus[0] * 100:F0}%"; //The '$' character in these allows us to use string interpolation.  Without that, it would simply display everything as one text.
                                                                              //this prints the label as index 0 of both the supply category and readiness status.  Because readiness status is stored as a decimal,
                                                                              //we convert it to a percentage by multiplying it be 100.  the F indicates we are displaying a float, and the 0 indicates that we are not displaying any decimal
                                                                              //values to prevent something like, 99.9999999%.
            fuel.Text = $"{supplyCat[1]}: {readinessStatus[1] * 100:F0}%";
            munitions.Text = $"{supplyCat[2]}: {readinessStatus[2] * 100:F0}%";
            medicalSupplies.Text = $"{supplyCat[3]}: {readinessStatus[3] * 100:F0}%";
            maintenanceEquipment.Text = $"{supplyCat[4]}: {readinessStatus[4] * 100:F0}%";
        }

        private void purchaseRations_Click(object sender, EventArgs e)
        {
            if (budget > supplyCost[0] && readinessStatus[0] < .99F) //This pattern is repeated  in similar manner for all of the purchase buttons.  It uses the information from both of the arrays declared previously
                                                                     //to compare the cost of that supply item and the readiness status to the amount left in the budget to ensure that the player
                                                                     //has both enough funding to make the purchase and that they are not capped out on supplies.
            {
                readinessStatus[0] = readinessStatus[0] + .01F;  //if the purchase is successful, the player receives a 1% increase in readiness for that category
                budget = budget - supplyCost[0]; //This updates the budget.  Note the index included, all arrays are created so that the line can be reused with a simple change in the index number
                                                 //because the arrays are declared in order, as long as the same number is used, e.g. 0 to 0, 1 to 1, etc., the correct information will be pulled.
                rations.Text = $"{supplyCat[0]}: {readinessStatus[0] * 100:F0}%"; //this updates the appropriate label so that the information is seen on screen and not hidden in the background to avoid any nasty surprises.
                budgetLabel.Text = $"Budget: {budget:N0}"; //And finally, we update the budget label itself so the player can see how much they have left to spend.
            }
            else
            {
                MessageBox.Show(purchaseError); //If your readiness status is already 100% or you don't have enough money to make the purchase, the player gets a pop-up window letting them know they can't 
                                                //make the purchase
            }
        }
        private void purchaseFuel_Click(object sender, EventArgs e)
        {
            if (budget > supplyCost[1] && readinessStatus[1] < .99F) //Since we made our code re-usable, the remaining buttons follow a similar pattern with the indices updated
            {
                readinessStatus[1] = readinessStatus[1] + .01F;
                budget = budget - supplyCost[1];
                fuel.Text = $"{supplyCat[1]}: {readinessStatus[1] * 100:F0}%";
                budgetLabel.Text = $"Budget: {budget:N0}";
            }
            else
            {
                MessageBox.Show(purchaseError);
            }
        }

        private void purchaseMunitions_Click(object sender, EventArgs e)
        {
            if (budget > supplyCost[2] && readinessStatus[2] < .99F)
            {
                readinessStatus[2] = readinessStatus[2] + .01F;
                budget = budget - supplyCost[2];
                munitions.Text = $"{supplyCat[2]}: {readinessStatus[2] * 100:F0}%";
                budgetLabel.Text = $"Budget: {budget:N0}";
            }
            else
            {
                MessageBox.Show(purchaseError);
            }
        }

        private void purchaseMedicalSupplies_Click(object sender, EventArgs e)
        {
            if (budget > supplyCost[3] && readinessStatus[3] < .99F)
            {
                readinessStatus[3] = readinessStatus[3] + .01F;
                budget = budget - supplyCost[3];
                medicalSupplies.Text = $"{supplyCat[3]}: {readinessStatus[3] * 100:F0}%";
                budgetLabel.Text = $"Budget: {budget:N0}";
            }
            else
            {
                MessageBox.Show(purchaseError);
            }
        }
        private void purchaseMaintenanceEquipment_Click(object sender, EventArgs e)
        {
            if (budget > supplyCost[4] && readinessStatus[4] < .99F)
            {
                readinessStatus[4] = readinessStatus[4] + .01F;
                budget = budget - supplyCost[4];
                maintenanceEquipment.Text = $"{supplyCat[4]}: {readinessStatus[4] * 100:F0}%";
                budgetLabel.Text = $"Budget: {budget:N0}";
            }
            else
            {
                MessageBox.Show(purchaseError);
            }
        }
        private void endDay_Click(object sender, EventArgs e)//The order of events here has to be accurate - we start with first checking to ensure that no failure state has been reached.
        {
            for (int i = 0; i < 5; i++) //this sets up a loop  to evaluate our readiness status in each category.  The variable i is pretty much the programming version of 'x', since x in computers
                                        //generally more about a coordinate location. We don't have to declare it elsewhere, because it's only being used for this loop.
            {
                if (i == 0) //Rations burn at about 3% per day, so at the end of the day we lower the value in the array
                {
                    readinessStatus[i] = readinessStatus[i] - .03F;
                }
                else if (i == 1) //Here we're looking at fuel, and we burn about 2% per day
                {
                    readinessStatus[i] = readinessStatus[i] - .02F;
                }
                else //this cycles through the remaining classes, burning about 1% per day.
                {
                    readinessStatus[i] = readinessStatus[i] - .01F;
                }
                if (readinessStatus[i] < .7F || budget < 0) //this checks to see if we've reached a failure state before letting us continue onto the next day
                {
                    gameOverFailed = true;
                    MessageBox.Show("The Post Commander wants to see you in his office, Lieutenant");
                    Application.Exit();
                }
            } //That may seem like a lot of nested information, but we need to make sure we've not reached a failure state before coninuing on with the day.
            if (gameOverFailed == false && day == 5)
            {
                gameOverSuccess = true;
                MessageBox.Show("Great job, Lieutenant!  Go get some rest and get ready for next week.  Also, you have Staff Duty on Saturday.");
                Application.Exit(); //The most common way to exit and application
            }
            else if (gameOverFailed == false)
            {
                day++; //adds one to the day
                date.Text = $"Day: {day}"; //updates the day label
               
                Random randomEventChance = new Random();
                int d100 = randomEventChance.Next(1, 101); //This one took me a while to figure out - the first number is inclusive, but the second number is not, so it'll  give me some number between 1 and 100, basically our percentage die
                                                           //for a random events table.  We put it here because even though it's a new variable, setting up at the front would mean we only have one event and 
                                                           //we want a new one each day.
               
                //if we roll less than a 50, a random event occurs that introduces some sort of problem to our logistics program
                if (d100 < 50)
                {
                    Random randomEventCardDraw = new Random();
                    int cardDraw = randomEventCardDraw.Next(0, 5);
                    MessageBox.Show(randomEventCard[cardDraw]);
                    readinessStatus[cardDraw] = readinessStatus[cardDraw] - .25F;
                }
                
                //this block updates all of the player's labels for the following day/
                rations.Text = $"Rations: {readinessStatus[0] * 100:F0}%";
                fuel.Text = $"Fuel: {readinessStatus[1] * 100:F0}%";
                munitions.Text = $"Munitions: {readinessStatus[2] * 100:F0}%";
                medicalSupplies.Text = $"Medical Supplies: {readinessStatus[3] * 100:F0}%";
                maintenanceEquipment.Text = $"Maintenance Equipment: {readinessStatus[4] * 100:F0}%";
            }
        }
      
    }
}
