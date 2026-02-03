using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace module3challenge.Pages
{
    public class IndexModel : PageModel
    {
        // get hungerLevel and dayOfWeek from the form
        // BindProperty is used for razor page model binding
        // need to bind views and models together

        [BindProperty]
        public int HungerLevel { get; set; }

        [BindProperty]
        public int DayOfWeek { get; set; }

        public string HungerMessage { get; set; } = string.Empty;
        public string SoundMessage { get; set; } = string.Empty;
        public string DayMessage { get; set; } = string.Empty;

        public void OnPost()
        {

            // Add your if-else statement here

            if (HungerLevel >= 8)
            {
                HungerMessage = "Lion: Roar! I need a big meal!";
            }
            else if (HungerLevel >= 5)
            {
                HungerMessage = "Monkey: Ooh ooh! I'll take some bananas.";
            }
            else
            {
                HungerMessage = "Tortoise: Slow and steady—I'll have some lettuce.";
            }


            // Add your ternary operator here

            SoundMessage = (HungerLevel >= 8) ? "Listen to the Lion: Roar!" : "Listen to the Monkey: Ooh ooh!";

            // Add your switch statement here


            switch (DayOfWeek)
            {
                case 1:
                    DayMessage = "Sunday: Lion Feeding Show!";
                    break;
                case 2:
                    DayMessage = "Monday: Monkey Acrobatics!";
                    break;
                case 3:
                    DayMessage = "Tuesday: Tortoise Race Today!";
                    break;
                case 4:
                    DayMessage = "Wednesday: Elephant Bath Time!";
                    break;
                case 5:
                    DayMessage = "Thursday: Giraffe Tall Tales!";
                    break;
                case 6:
                    DayMessage = "Friday: Penguin Parade!";
                    break;
                case 7:
                    DayMessage = "Saturday: Zookeeper Meet & Greet!";
                    break;
                default:
                    DayMessage = "Just another wonderful day at the zoo!";
                    break;
            }
        }
    }
}
