using System.ComponentModel.DataAnnotations;

namespace OishiBite.Models.MenuModels
{
    public class MenuReviewViewModel
    {
        public int M_Id { get; set; }
        public string Name { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment { get; set; }
    }

}
