using System.ComponentModel.DataAnnotations;

namespace AppMvc.ViewModels
{
	public class Seed
    {
        public int NrOfFriends { get; set; }

        [Required(ErrorMessage = "You must enter nr of items to seed")]
        public int NrOfItemsToSeed { get; set; } = 100;

        public bool RemoveSeeds { get; set; } = true;
    }
}

