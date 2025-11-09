using System.ComponentModel.DataAnnotations;

namespace CodebridgeTestTask.Contract.Requests
{
    public class InsertDogRequest
    {
        public int DogId { get; set; }
        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [StringLength(255)]
        public string Color { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Tail length must be positive")]
        public int TailLength { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Weight must be positive")]
        public int Weight { get; set; }
    }
}
