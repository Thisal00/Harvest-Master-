using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Harvest_Master
{
    public partial class Assistant : Form
    {
        private List<BotRule> rules;

        public Assistant()
        {
            InitializeComponent();
            FormHelper.DisableCloseAndMaximize(this);

            try { this.Icon = new Icon(Properties.Settings.Default.IconPath); } catch { }

            themeapply();

            flowChat.WrapContents = false;
            flowChat.AutoScroll = true;
            flowChat.FlowDirection = FlowDirection.TopDown;

            txtUser.KeyDown += txtUser_KeyDown;
            btnSend.Click += btnSend_Click;

            rules = BuildRules();
        }

        private void themeapply()
        {
            try
            {
                cuiButton1.Image = Image.FromFile(Properties.Settings.Default.Logo1Path);
                if (Properties.Settings.Default.ThemeSelect == 1)
                {
                    cuiGradientPanel1.PanelColor1 = Properties.Settings.Default.SecondaryDark;
                    cuiGradientPanel1.PanelColor2 = Properties.Settings.Default.PrimaryDark;
                    label1.ForeColor = Properties.Settings.Default.ForeDark;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load theme.\n" + ex.Message,
                                "Theme Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private List<BotRule> BuildRules() => new List<BotRule>
        {
            new BotRule(
                    new[] { "0","hi", "hello", "help" },
                    "Hello! I am your assistant, ready to guide you.\n\n" +
                    "Please select an option from the list below and enter its number to continue:\n\n" +
                    "1 - System Tutorials\n" +
                    "2 - Soil Types\n" +
                    "3 - Paddy Varieties\n" +
                    "4 - Pest & Diseases\n" +
                    "5 - Fertilizer Types"
           ),

           new BotRule(
                    new[] { "1", "system tutorials", "tutorials" },
                    "I am ready to help you with System Tutorials. Please select an option from the list below by entering the corresponding number:\n\n" +
                    "T1: Admin Login\n" +
                    "T2: Alerts\n" +
                    "T3: Assistant\n" +
                    "T4: Compare\n" +
                    "T5: Crop Cycle Manager\n" +
                    "T6: Dashboard\n" +
                    "T7: Email Sender\n" +
                    "T8: Field Manager\n" +
                    "T9: Harvest Data Editor\n" +
                    "T10: Harvest Manager\n" +
                    "T11: Irrigation Manager\n" +
                    "T12: Map\n" +
                    "T13: Reset Password\n" +
                    "T14: Settings\n" +
                    "T15: Weather\n" +
                    "T16: Info\n" +
                    "0: Main Menu"
           ),
           new BotRule(
                    new[] { "2", "soil", "soil types" },
                    "I am ready to assist you with soil types and details.\n\n" +
                    "Please select a soil type from the list below:\n\n" +
                    "ST1 - Alluvial Soil\n" +
                    "ST2 - Bog and Half Bog Soil\n" +
                    "ST3 - Clayey Soil\n" +
                    "ST4 - Grumosols Soil\n" +
                    "ST5 - Immature Brown Loamy Soil\n" +
                    "ST6 - Lateritic Soil\n" +
                    "ST7 - Loamy Soil\n" +
                    "ST8 - Low Humic Gley Soil (LHG)\n" +
                    "ST9 - Meadow Podzolic Soil\n" +
                    "ST10 - Non-Calcic Brown Soil (NCB)\n" +
                    "ST11 - Peat Soil\n" +
                    "ST12 - Peaty Soil\n" +
                    "ST13 - Reddish Brown Earth (RBE)\n" +
                    "ST14 - Reddish Brown Lateritic Soil\n" +
                    "ST15 - Red-Yellow Latosols\n" +
                    "ST16 - Red-Yellow Podzolic Soil (RYP)\n" +
                    "ST17 - Regosols\n" +
                    "ST18 - Rendzina Soil\n" +
                    "ST19 - Saline Soil\n" +
                    "ST20 - Sandy Soil\n" +
                    "ST21 - Solodized Solonetz Soil\n" +
                    "ST22 - Solonetz Soil\n" +
                    "0: Main Menu"
           ),
           new BotRule(new[] { "3", "paddy", "paddy varieties" },
                    "Paddy Varieties (PV): I am ready to assist you with paddy varieties. Please select one from the list below and enter its code:\n" +
                    "PV1 - At 362\n" +
                    "PV2 - BG 300\n" +
                    "PV3 - BG 352\n" +
                    "PV4 - BG 358\n" +
                    "PV5 - BG 379-2\n" +
                    "PV6 - BG 94-1\n" +
                    "PV7 - Kalu Heenati\n" +
                    "PV8 - Kuruluthuda\n" +
                    "PV9 - LD 365\n" +
                    "PV10 - Madathawalu\n" +
                    "PV11 - Ma-Vee\n" +
                    "PV12 - Pachchaperumal\n" +
                    "PV13 - Rath Suwandel\n" +
                    "PV14 - Suwandel\n" +
                    "0: Main Menu"
           ),
           new BotRule(new[] { "4", "pest", "disease", "pest diseases" },
                    "Pest & Diseases (PD): I am ready to assist you with common paddy pests and diseases. Please select one from the list below and enter its code:\n" +
                    "PD1 - Rice Blast\n" +
                    "PD2 - Brown Spot\n" +
                    "PD3 - Sheath Blight\n" +
                    "PD4 - Bacterial Leaf Blight\n" +
                    "PD5 - Tungro Virus\n" +
                    "PD6 - Whitebacked Planthopper\n" +
                    "PD7 - Brown Planthopper\n" +
                    "PD8 - Leaf Folder\n" +
                    "PD9 - Stem Borer\n" +
                    "PD10 - Gall Midge\n" +
                    "PD11 - Rice Hispa\n" +
                    "PD12 - Rice Root-Knot Nematode\n" +
                    "PD13 - False Smut\n" +
                    "PD14 - Sheath Rot\n" +
                    "0: Main Menu"
           ),
           new BotRule(new[] { "5", "fertilizer", "fertilizer types", "fertilizers" },
                    "Fertilizer Types (FT): I am ready to assist you with different fertilizer types used in paddy cultivation. Please select one from the list below and enter its code:\n" +
                    "FT1 - Urea (Nitrogen)\n" +
                    "FT2 - Ammonium Sulfate (Nitrogen)\n" +
                    "FT3 - Single Superphosphate (Phosphorus)\n" +
                    "FT4 - Triple Superphosphate (Phosphorus)\n" +
                    "FT5 - Muriate of Potash (Potassium)\n" +
                    "FT6 - Sulfate of Potash (Potassium)\n" +
                    "FT7 - Zinc Sulfate (Micronutrient)\n" +
                    "FT8 - Borax (Micronutrient)\n" +
                    "FT9 - Gypsum (Calcium/Sulfur)\n" +
                    "FT10 - Organic Manure/Compost\n" +
                    "0: Main Menu"
           ),
           new BotRule(
                    new[] { "t1", "admin login" },
                    "Admin Login:\n\n" +
                    "The Admin Login interface allows authorized users to securely access the system. " +
                    "Enter your username and password in the respective fields and click 'Login'. " +
                    "If your credentials are correct, you will see a confirmation message and be directed to the Dashboard.\n\n" +
                    "If you forget your password, click the 'Forgot Password' link below the password field. " +
                    "An OTP will be sent to your email used in the system, allowing you to reset your password in the Password Reset window.\n\n" +
                    "To exit the application, use the 'Exit' button." + "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t2", "alerts" },
                    "Alerts:\n\n" +
                    "You can access Alerts by clicking the Alerts icon within the icons at the top right corner of the Dashboard. " +
                    "The Alerts section keeps you informed about important field updates. " +
                    "You will receive alerts when fields approach specific stages, such as seedling or harvesting, a few days in advance. \n\n" +
                    "The 'Note' field shows the total number of alerts you have received today, while the 'Alert' field displays the details of each alert. " +
                    "You can easily navigate through alerts using the 'Previous' and 'Next' buttons. \n\n" +
                    "To close the Alerts window, click the 'Exit' button."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t3", "assistant" },
                    "Assistant:\n\n" +
                    "You can access the Assistant by clicking the Assistant icon within the icons at the top right corner of the Dashboard. " +
                    "The Assistant can guide you on using and understanding system functions. " +
                    "You can choose from a list of available commands, and the Assistant will provide details based on your input. " +
                    "Assistant can provide important details about topics such as Soil Types, Paddy Varieties, Pest & Diseases, Fertilizer Types as well.\n\n" +
                    "To interact with the Assistant, type your command into the text field at the bottom left corner and click the 'Send' button. " +
                    "Your messages and the Assistant’s responses will appear on the right side of the window. \n\n" +
                    "Please note that the Assistant only accepts valid commands, which can be viewed at any time by typing 'help'.\n\n" +
                    "To close the Assistant, click the 'Exit' button."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t4", "compare" },
                    "Compare:\n\n" +
                    "The Compare window allows you to analyze and compare up to three different sets of harvest data. " +
                    "You can access this feature by clicking the 'Compare' button in the Harvest Manager window.\n\n" +
                    "Enter up to three Field IDs, three Years, and select the Seasons from the available drop-down lists. " +
                    "After filling in the criteria, click the 'Search' icon to view the relevant harvest data side by side, " +
                    "making it easier to identify differences and similarities.\n\n" +
                    "You can generate a PDF report of your comparison by using the 'Export' button. " +
                    "To reset the fields, click the 'Clear' button. " +
                    "Click 'Exit' to close the Compare window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t5", "crop cycle manager" },
                    "Crop Cycle Manager:\n\n" +
                    "The Crop Cycle Manager allows you to add, edit, and manage crop cycles. " +
                    "You can access it by clicking the 'Crop Cycles' button on the left side of the Dashboard.\n\n" +
                    "To add a new crop cycle, enter the Field ID, Year, select the Season, specify the Acres, choose the Crop Type, and select the Date Planted. " +
                    "Click 'Add' to save the data. The system will automatically calculate the number of days since planting and determine the current crop stage.\n\n" +
                    "To edit existing records, enter the Field ID, Year, and Season, then click the 'Search' icon to load the data. " +
                    "Make the necessary changes and click 'Update' to save them.\n\n" +
                    "You can remove a crop cycle by clicking 'Delete'. " +
                    "Use the 'Clear' button to reset all text fields. " +
                    "Click 'Export' to generate a PDF report of the crop cycle data."+
                    "Click 'Exit' to close the Crop Cycle Manager window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t6", "dashboard" },
                    "Dashboard:\n\n" +
                    "The Dashboard is the central hub of the system, giving you quick access to key functions and an overview of important data.\n\n" +
                    "On the left side of the Dashboard, you can access major features such as Field Manager, Crop Cycle Manager, Irrigation Planner, Harvest Manager, and Settings. " +
                    "On the top-right corner, buttons are available to quickly open the Assistant, Email Sender, Weather, Alerts, and System Info.\n\n" +
                    "The main body of the Dashboard displays summarized details, including the number of fields registered, number of crop types planted, total land capacity (in acres), most cultivated crop, least cultivated crop, and current land usage.\n\n" +
                    "To log out of the system, use the 'Log Out' button located at the bottom-left corner of the Dashboard."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t7", "email sender" },
                    "Email Sender:\n\n" +
                    "The Email Sender allows you to quickly send emails directly from the system. " +
                    "You can access it by clicking the 'Email' icon in the top-right button set of the Dashboard.\n\n" +
                    "The 'From' field displays your registered email address, which is used to send messages. " +
                    "Enter the recipient’s email address in the 'To' field. The system automatically saves entered addresses for convenient future use. " +
                    "Add a subject in the 'Subject' field and type your message content in the body area.\n\n" +
                    "To include attachments, click the 'Attachment' icon and select the files. Attached files will be listed in a drop-down menu for review. " +
                    "Click 'Send' to send the email or 'Exit' to close the Email Sender window.\n\n" +
                    "Ensure that valid email addresses are entered for successful delivery."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t8", "field manager" },
                    "Field Manager:\n\n" +
                    "The Field Manager allows you to add, edit, and manage fields within the system. " +
                    "You can access it from the Manage Fields button on the left side of the Dashboard.\n\n" +
                    "When registering a new field, the system automatically generates a unique Field ID—be sure to keep this ID for future use. " +
                    "You can assign a custom name in the 'Assigned Name' field. By clicking the 'Map' button and selecting a location in the Map window, " +
                    "the Province, District, and Address fields will be filled automatically, though the address can still be edited manually.\n\n" +
                    "Specify the field size (in acres), select Ownership type and Soil type from the drop-down lists, and choose the Date Registered using the date picker. " +
                    "Additional notes about the field can be entered in the 'Additional Notes' box.\n\n" +
                    "Click 'Register' to save the field, 'Clear' to reset all fields, or enter a Field ID and click 'Search' to load existing data. " +
                    "Loaded data can be updated using the 'Update' button or removed using the 'Delete' button. " +
                    "Click 'Exit' to close the Field Manager window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t9", "harvest data editor" },
                    "Harvest Data Editor:\n\n" +
                    "The Harvest Data Editor allows you to add or edit harvest data records in the system. " +
                    "It can be accessed by clicking the 'Input/Edit Data' button in the top-right corner of the Harvest Manager window.\n\n" +
                    "To add a new record, enter the Field ID, Year, and select the Season from the drop-down menu. " +
                    "Then provide the Total Harvest (in kilograms), Total Cost (in LKR), and Price per Kilogram (in LKR). " +
                    "Click 'Save' to store the data in the system, or 'Clear' to reset all fields.\n\n" +
                    "To edit existing records, enter the Field ID, Year, and Season, then click the 'Search' icon to load the data. " +
                    "You can then update the information and click 'Update' to save changes, or 'Delete' to remove the record entirely. " +
                    "Click 'Exit' to close the Harvest Data Editor window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t10", "harvest manager" },
                    "Harvest Manager:\n\n" +
                    "The Harvest Manager provides a detailed overview of harvest data. " +
                    "It can be accessed by clicking the 'Manage Harvest' button on the left side of the Dashboard.\n\n" +
                    "Enter the Field ID, Year, and select the Season, then click the 'Search' button to load the relevant harvest data. " +
                    "The system will display key metrics including Total Harvest (kg), Acres, Harvest per Acre, Total Cost, Total Income, " +
                    "Total Profit, Cost per Kilogram, Price per Kilogram, Profit per Kilogram all in LKR, Crop Type, and Profit-to-Cost ratio as a percentage.\n\n" +
                    "You can generate a PDF report of this data using the 'Export' button, or open the 'Compare' window to analyze multiple records side by side. " +
                    "Use the 'Clear' button to reset all fields, or click 'Input/Edit Data' to access the Harvest Data Editor for modifications. " +
                    "Click 'Exit' to close the Harvest Manager window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
           ),
           new BotRule(
                    new[] { "t11", "irrigation manager" },
                    "Irrigation Manager:\n\n" +
                    "The Irrigation Manager helps you plan water requirements for your fields. " +
                    "It can be accessed by clicking the 'Plan Irrigation' button on the left side of the Dashboard.\n\n" +
                    "Enter the Field ID and click 'Search' to load the relevant data. The system will display details such as Field Name, Acres, Crop Type, Soil Type, " +
                    "Date Planted, Current Crop Stage, along with the average temperature and rainfall forecast for the upcoming week. " +
                    "Based on this information, the system calculates and shows the total irrigation required for the field in liters.\n\n" +
                    "You can generate a report using the 'Export' button, clear all input fields with 'Clear,' and close the Irrigation Manager window by clicking 'Exit'."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
            ),
            new BotRule(
                    new[] { "t12", "map" },
                    "Map:\n\n" +
                    "The Map feature allows you to select and pinpoint locations for your fields. " +
                    "It can be accessed by clicking the 'Map' button within the Field Manager.\n\n" +
                    "Select any location on the map, and the system will automatically detect the Latitude, Longitude, Province, District, and Address. " +
                    "Click the 'Set' button to transfer these details directly into the corresponding Field Manager textboxes.\n\n" +
                    "Click 'Exit' to close the Map window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
            ),
            new BotRule(
                    new[] { "t13", "reset password" },
                    "Reset Password:\n\n" +
                    "The Reset Password feature can be accessed by clicking 'Forgot Password' on the Admin Login screen. " +
                    "An OTP will be sent to your registered email, which you must enter in the OTP fields within this window. " +
                    "A timer indicates the OTP expiry, so make sure to enter the code and reset your password before the timer runs out. " +
                    "If the timer expires, click 'Resend' to receive a new OTP.\n\n" +
                    "Enter your new password in the 'New Password' field and confirm it in the 'Verify Password' field. " +
                    "Click 'Save' to update your password. If the OTP is correct and both password fields match, your password will be successfully reset and can be used immediately.\n\n" +
                    "Click 'Exit' to close the Reset Password window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
            ),
            new BotRule(
                    new[] { "t14", "settings" },
                    "Settings:\n\n" +
                    "The Settings window can be accessed by clicking the 'Settings' button on the left side of the Dashboard.\n\n" +
                    "In the **Change Password** section, you can update your login password by filling in your current password, entering a new password, and confirming it in the verify password field. " +
                    "Click the 'Change' button to save your new password.\n\n" +
                    "The **Preferences** section allows you to customize and configure various system options. You can update your Business Name, which will be displayed in generated PDF reports. " +
                    "You can change your system logos by clicking the 'Pick' buttons for each Logo 1 and Logo 2, selecting an image through the file dialog window, and the selected image paths will then be shown under each logo field. " +
                    "Update your Email Address and App Password (Pass Key Field), which are required for sending emails through the Email Sender. " +
                    "You can switch between Light and Dark themes using the drop-down menu under Theme, to adjust the system’s appearance. " +
                    "The Database Connection String field displays your system’s database path, which can be updated if necessary.\n\n" +
                    "After making changes, click 'Save' to apply them. Use 'Exit' to close the Settings window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
            ),
            new BotRule(
                    new[] { "t15", "weather" },
                    "Weather:\n\n" +
                    "The Weather window can be opened by clicking the 'Weather' button in the top-right corner of the Dashboard. " +
                    "This feature provides a 7-day weather forecast for your registered fields.\n\n" +
                    "At the top of the window, there are two drop-down menus. The first allows you to select a field name from your list of registered fields, and the second lets you choose a date within the 7-day forecast range (including today). " +
                    "After selecting a field and date, click the 'Search' button to load the weather data.\n\n" +
                    "The system will display details such as Maximum and Minimum Temperatures, Rainfall, Showers, Maximum UV Index, Clear-Sky UV Index, Wind Speed, and Wind Gust Speed. " +
                    "It also shows the Weather Code and a brief description of the expected conditions.\n\n" +
                    "Click 'Exit' to close the Weather window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
            ),
            new BotRule(
                    new[] { "t16", "info" },
                    "Info:\n\n" +
                    "The Info window can be accessed by clicking the 'Info' button in the top-right corner of the Dashboard. " +
                    "It provides details about the system, its developers, and contact information.\n\n" +
                    "You can navigate through the main sections—About, Developers, and Contact Us—using the outer 'Next' and 'Previous' buttons. " +
                    "In the Developers section, use the inner navigation buttons to browse through individual developers, with their photo, name, and contribution displayed. " +
                    "In the Contact Us section, inner navigation lets you view different contact methods, with their name, icon, and details shown.\n\n" +
                    "Click 'Exit' to close the Info window."+ "\n\n1: System Tutorials Menu \n\n0: Main Menu"
            ),
            new BotRule(new[] { "st1", "alluvial", "alluvial soil" },
                "Alluvial Soil (ST1): Exceptionally fertile, rich in potash, phosphoric acid, and lime. Its porosity allows aeration while holding water well, making it one of the best soils for paddy cultivation. Found in river plains and deltas, it supports high yields with minimal amendments."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st2", "bog", "bog soil", "half bog soil" },
                "Bog and Half-Bog Soil (ST2): High in organic matter, waterlogged, and acidic in nature. While fertility is good, excessive moisture can affect seedling growth. With proper drainage and organic management, these soils can sustain moderate paddy yields."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st3", "clay", "clayey", "clayey soil" },
                "Clayey Soil (ST3): Heavy soils with strong water retention capacity, ideal for maintaining flooded conditions in paddy fields. Care is needed to prevent compaction, and puddling is recommended to keep soil suitable for rice growth."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st4", "grumosols", "grumosols soil" },
                "Grumosols Soil (ST4): Cracking clay soils that expand and contract with moisture changes. They retain water well and are highly suitable for rice cultivation in areas with alternating wet and dry seasons."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st5", "immature brown loamy", "brown loamy soil" },
                "Immature Brown Loamy Soil (ST5): Young loamy soils with moderate fertility and balanced drainage. With irrigation and organic matter input, they support stable paddy yields."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st6", "laterite", "lateritic soil", "laterite soil" },
                "Lateritic Soil (ST6): Highly weathered and acidic, low in organic matter and nutrients. Without improvement yields are low, but with liming, manuring, and irrigation these soils can support healthy paddy crops."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st7", "loam", "loamy", "loamy soil" },
                "Loamy Soil (ST7): A balanced mix of sand, silt, clay, and humus. It combines good aeration, water retention, and fertility, making it one of the most favorable soils for paddy cultivation."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st8", "low humic gley", "lhg", "low humic gley soil" },
                "Low Humic Gley Soil (ST8): Periodically waterlogged soils with low organic matter. They can be productive for paddy if organic fertilizers are added to improve fertility."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st9", "meadow podzolic", "podzolic soil" },
                "Meadow Podzolic Soil (ST9): Acidic and nutrient-poor soils due to leaching. To make them suitable for rice, liming and heavy fertilization are necessary along with organic matter addition."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st10", "non calcic brown", "non calcic brown soil", "ncb soil" },
                "Non-Calcic Brown Soil (ST10): Neutral to slightly acidic with moderate fertility. Generally suitable for rice cultivation with balanced fertilization and water management."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st11", "peat", "peat soil" },
                "Peat Soil (ST11): Very rich in organic matter and excellent in water holding. Well-suited for flooded paddy, but prone to compaction and subsidence over time, requiring careful management."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st12", "peaty", "peaty soil" },
                "Peaty Soil (ST12): Similar to peat, highly organic and moisture-retentive. Supports paddy well but may shrink or lose fertility with prolonged use, requiring organic replenishment."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st13", "reddish brown earth", "rbe soil" },
                "Reddish Brown Earth (ST13): Moderately fertile and well-drained soils. With bunding or leveling, they can hold water well for paddy, and respond positively to fertilizers."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st14", "reddish brown lateritic", "reddish brown lateritic soil" },
                "Reddish Brown Lateritic Soil (ST14): Rich in iron but poor in organic matter and fertility. They can support rice when improved with irrigation, organic matter, and chemical fertilizers."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st15", "red yellow latosols", "latosols" },
                "Red-Yellow Latosols (ST15): Intensively weathered tropical soils, low in fertility and organic matter. Require liming, manuring, and good water control to sustain paddy."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st16", "red yellow podzolic", "ryp soil", "red yellow podzolic soil" },
                "Red-Yellow Podzolic Soil (ST16): Acidic and nutrient-depleted. They need liming and heavy fertilizer application, along with organic input, to become suitable for rice cultivation."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st17", "regosols", "regosol" },
                "Regosols (ST17): Young soils with sandy texture, low in nutrients and poor water-holding. Rice cultivation requires frequent irrigation and fertilizer support."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st18", "rendzina", "rendzina soil" },
                "Rendzina Soil (ST18): Shallow but rich in organic matter. Retains moisture well but limited root depth can affect paddy. Works best with shallow-rooted rice varieties."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st19", "saline", "saline soil" },
                "Saline Soil (ST19): High in soluble salts, which restrict rice growth. These soils must be leached, managed with salt-tolerant rice varieties, and supported with proper drainage."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st20", "sandy", "sandy soil" },
                "Sandy Soil (ST20): Poor in nutrients and low water retention. Paddy requires intensive irrigation and fertilization to grow in these soils."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st21", "solodized solonetz", "solodized solonetz soil" },
                "Solodized Solonetz Soil (ST21): Dense soils with hardpan layers and poor drainage. Require deep tillage, gypsum application, and amendments to become fit for paddy."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "st22", "solonetz", "solonetz soil" },
                "Solonetz Soil (ST22): Alkaline soils with compact layers that restrict root penetration and water flow. Paddy cultivation is possible only after reclamation and amendment with gypsum and organic matter."+ "\n\n2: Soil Types Menu \n\n0: Main Menu"
            ),
            new BotRule(new[] { "pv1", "at 362", "at362" },
                "At 362 (PV1): High-yielding variety suitable for wet and intermediate zones. Matures in 110–115 days. Resistant to blast and bacterial leaf blight. Adaptable to both irrigated and rainfed conditions, requires 12–15 cm water depth during vegetative growth."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv2", "bg 300", "bg300" },
                "BG 300 (PV2): Medium-duration variety with good grain quality. Matures in 115–120 days. Moderate resistance to major pests and diseases. Thrives in well-irrigated conditions and produces uniform panicles."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv3", "bg 352", "bg352" },
                "BG 352 (PV3): High-yield, short-duration variety (105–110 days). Tolerant to moderate drought and flood. Performs well in irrigated and rainfed lowlands. Resistant to leaf blast."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv4", "bg 358", "bg358" },
                "BG 358 (PV4): Disease-resistant variety, maturing in 110–115 days. Suitable for irrigated paddy fields. Moderate tillering capacity with uniform grain size."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv5", "bg 379-2", "bg379-2" },
                "BG 379-2 (PV5): Early maturing variety (100–105 days) with stable yield. Performs well under both wet and intermediate zones. Resistant to bacterial leaf blight and sheath blight."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv6", "bg 94-1", "bg94-1" },
                "BG 94-1 (PV6): Medium-duration variety (115 days), high milling recovery and good grain quality. Suitable for irrigated lowlands with moderate fertility soils."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv7", "kalu heenati", "kaluheenati" },
                "Kalu Heenati (PV7): Traditional aromatic variety, medium yield, maturing in 120–125 days. Adapted to wet zones. Requires careful water management and moderate fertilization."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv8", "kuruluthuda", "kuruluthuda" },
                "Kuruluthuda (PV8): Traditional variety adapted to wet zone conditions. Medium yield, maturing in 120 days. Resistant to lodging and moderate tolerance to pests."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv9", "ld 365", "ld365" },
                "LD 365 (PV9): Short-duration variety (95–100 days). High tillering, uniform maturity, suitable for intensive cropping. Performs well in irrigated and well-drained fields."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv10", "madathawalu", "madathawalu" },
                "Madathawalu (PV10): Traditional aromatic variety, medium yield, maturing in 120–125 days. Requires proper water management for optimal quality and fragrance."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv11", "ma-vee", "mavee" },
                "Ma-Vee (PV11): High-yield modern variety, maturing in 110–115 days. Resistant to major pests and diseases. Performs well in irrigated lowlands with high fertility."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv12", "pachchaperumal", "pachchaperumal" },
                "Pachchaperumal (PV12): Submergence-tolerant variety, maturing in 115–120 days. Suitable for flood-prone areas. Moderate yield with high survival under temporary waterlogging."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv13", "rath suwandel", "rathsuwandel" },
                "Rath Suwandel (PV13): Red rice variety, aromatic, medium yield. Matures in 120 days. Adapted to wet zone conditions, requires careful nutrient management for quality grains."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pv14", "suwandel", "suwandel" },
                "Suwandel (PV14): Traditional aromatic variety, medium yield, maturing in 120–125 days. Excellent fragrance and grain quality, prefers wet zones with controlled irrigation."+ "\n\n3: Paddy Varieties Menu \n\n0: Main Menu"
            ),
            new BotRule(new[] { "pd1", "rice blast", "blast" },
                "Rice Blast (PD1): Caused by the fungus Magnaporthe oryzae. Symptoms: diamond-shaped lesions on leaves, nodes, and panicles. Management: use resistant varieties, balanced nitrogen fertilization, proper spacing, and fungicide sprays when necessary."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd2", "brown spot" },
                "Brown Spot (PD2): Fungal disease causing brown lesions on leaves and grains. Common in low-fertility soils. Management: maintain adequate potassium, use resistant varieties, remove infected residues, and apply fungicides if severe."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd3", "sheath blight" },
                "Sheath Blight (PD3): Caused by Rhizoctonia solani. Symptoms: water-soaked lesions on leaf sheaths, spread to leaves and panicles. Management: improve plant spacing, proper fertilization, crop rotation, and fungicide application."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd4", "bacterial leaf blight", "blb" },
                "Bacterial Leaf Blight (PD4): Xanthomonas oryzae infection. Symptoms: yellowing and drying of leaf margins, reduced tillering. Management: use resistant varieties, maintain proper nitrogen levels, remove infected seedlings, and apply recommended bactericides."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd5", "tungro virus", "tungro" },
                "Tungro Virus (PD5): Viral disease transmitted by leafhoppers. Symptoms: stunted growth, yellow-orange discoloration of leaves, reduced tillers. Management: use resistant varieties, control leafhopper vectors with insecticides, remove infected plants."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd6", "whitebacked planthopper", "wbph" },
                "Whitebacked Planthopper (PD6): Sucks sap from stems causing hopper burn and yield loss. Management: monitor fields, maintain optimal water levels, release natural predators, and apply insecticides if infestations are high."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd7", "brown planthopper", "bph" },
                "Brown Planthopper (PD7): Sucks sap leading to hopper burn and stunted plants. Management: maintain proper water levels, avoid excessive nitrogen, encourage natural enemies, and use insecticides only when necessary."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd8", "leaf folder", "folder" },
                "Leaf Folder (PD8): Larvae fold leaves and feed inside causing reduced photosynthesis. Management: monitor fields regularly, remove affected leaves, use light traps, and apply insecticides if damage exceeds thresholds."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd9", "stem borer", "stem" },
                "Stem Borer (PD9): Larvae bore into stems, causing dead hearts and whiteheads. Management: use resistant varieties, adjust planting time, remove stubbles, and apply recommended insecticides."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd10", "gall midge", "midge" },
                "Gall Midge (PD10): Causes silver shoots due to larval feeding in growing points. Management: plant resistant varieties, maintain water management, destroy affected shoots, and apply insecticides if required."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd11", "rice hispa", "hispa" },
                "Rice Hispa (PD11): Adult beetles scrape leaf surfaces causing white streaks. Management: monitor populations, conserve natural predators, and use insecticides only when infestations are severe."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd12", "rice root-knot nematode", "nematode" },
                "Rice Root-Knot Nematode (PD12): Causes galls on roots, stunted growth, and yield loss. Management: crop rotation, resistant varieties, soil solarization, and nematicides where appropriate."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd13", "false smut", "smut" },
                "False Smut (PD13): Caused by Ustilaginoidea virens. Symptoms: greenish to yellow balls on grains. Management: avoid excess nitrogen, remove infected panicles, and apply fungicides if needed."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "pd14", "sheath rot", "sheath" },
                "Sheath Rot (PD14): Caused by fungi (Sarocladium oryzae). Symptoms: rot lesions on leaf sheaths, panicle discoloration. Management: use healthy seeds, balanced fertilization, and fungicides as necessary."+ "\n\n4: Pest & Diseases Menu \n\n0: Main Menu"
            ),
            new BotRule(new[] { "ft1", "urea" },
                "Urea (FT1): A high-nitrogen fertilizer (46% N). Promotes vegetative growth and tillering in paddy. Apply in split doses: basal at transplanting, top-dressing at tillering and panicle initiation. Avoid overuse to prevent lodging and nitrogen loss."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft2", "ammonium sulfate" },
                "Ammonium Sulfate (FT2): Contains 21% N and 24% sulfur. Provides nitrogen and sulfur for growth. Use in split applications during vegetative stage. Particularly useful in sulfur-deficient soils."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft3", "single superphosphate", "ssp" },
                "Single Superphosphate (FT3): Contains 16–20% P2O5 and 12% calcium. Promotes root development and early growth. Apply as basal dose before or at transplanting. Mix with soil for better availability."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft4", "triple superphosphate", "tsp" },
                "Triple Superphosphate (FT4): Contains 45–50% P2O5. Highly concentrated phosphorus source for root and tiller development. Apply as basal dose at transplanting or incorporation in soil."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft5", "muriate of potash", "mop" },
                "Muriate of Potash (FT5): Contains 60–62% K2O. Enhances drought resistance, grain filling, and disease tolerance. Apply in split doses, especially during panicle initiation and grain filling stages."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft6", "sulfate of potash", "sop" },
                "Sulfate of Potash (FT6): Contains 50% K2O and 18% sulfur. Suitable for sulfur-deficient soils. Enhances grain quality, disease resistance, and stress tolerance. Apply at basal or top-dressing stages."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft7", "zinc sulfate", "zn sulfate" },
                "Zinc Sulfate (FT7): Contains 33% Zn. Corrects zinc deficiency, promoting tillering and proper leaf development. Apply as soil or foliar application during vegetative stage."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft8", "borax", "boron" },
                "Borax (FT8): Contains 11% B. Essential for cell division, tillering, and grain formation. Apply in small doses as basal or foliar spray during early vegetative stage. Avoid over-application to prevent toxicity."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft9", "gypsum" },
                "Gypsum (FT9): Provides calcium and sulfur. Improves soil structure and fertility, especially in acidic or sodic soils. Apply as basal incorporation before or at transplanting."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),

            new BotRule(new[] { "ft10", "organic manure", "compost" },
                "Organic Manure/Compost (FT10): Provides slow-release nutrients and improves soil fertility, water retention, and microbial activity. Apply as basal incorporation before transplanting or during field preparation."+ "\n\n5: Fertilizer Types Menu \n\n0: Main Menu"
            ),
            new BotRule(new[] { "thank you", "thanks", "thx" },
                "You're welcome! I’m glad I could assist you. If you need more help, just type 'hi' 'hello' or 'help' to see the main menu again."
            )
        };

        private void btnSend_Click(object sender, EventArgs e)
        {
            var text = txtUser.Content.Trim();
            if (string.IsNullOrEmpty(text)) return;

            AddMessage(text, true);
            txtUser.Content = "";

            var reply = FindReply(text);
            AddMessage(reply, false);
            txtUser.PlaceholderText = "";
        }

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnSend.PerformClick();
            }
        }

        private string FindReply(string input)
        {
            var lowInput = input.ToLowerInvariant().Trim();

            foreach (var r in rules)
            {
                foreach (var k in r.Keywords)
                {
                    var keyword = k.ToLowerInvariant().Trim();
                    if (lowInput == keyword)  
                        return r.Response;
                }
            }

            return "Ohhh sorry! I didn’t recognize that command. Please enter a valid option or type 'help' to see the list of available commands.";
        }


        private void AddMessage(string text, bool isUser)
        {
            var container = new Panel
            {
                AutoSize = true,
                Dock = DockStyle.Top,
                Padding = new Padding(6),
            };

            var row = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                FlowDirection = isUser ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
            };

            var pic = new PictureBox
            {
                Image = isUser ? Properties.Resources.UserAvatar : Properties.Resources.BotAvatar,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(36, 36),
                Margin = new Padding(4),
            };

            var bubble = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(260, 0),
                Text = text,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Padding = new Padding(10),
                BackColor = isUser ? Color.LightGreen : Color.Gainsboro,
                ForeColor = Color.Black,
                Margin = new Padding(4),
            };

            row.Controls.Add(pic);
            row.Controls.Add(bubble);
            container.Controls.Add(row);
            flowChat.Controls.Add(container);

            flowChat.ScrollControlIntoView(container);
        }

        private class BotRule
        {
            public string[] Keywords { get; }
            public string Response { get; }
            public BotRule(string[] keywords, string response)
            {
                Keywords = keywords;
                Response = response;
            }
        }

        private void exitbutt_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
