using CodebridgeTestTask.Data.Entities;

namespace CodebridgeTestTask.Service.Commands
{
    public class InsertDogCommand
    {
        public int DogId { get; set; }
        public string Name { get; set; }

        public string Color { get; set; }

        public int TailLength { get; set; }

        public int Weight { get; set; }

        public Dog InsertDog()
        {
            var dog = new Dog
            {
                DogId = DogId,
                Name = Name,
                Color = Color,
                TailLength = TailLength,
                Weight = Weight
            };

            return dog;
        }
    }
}
