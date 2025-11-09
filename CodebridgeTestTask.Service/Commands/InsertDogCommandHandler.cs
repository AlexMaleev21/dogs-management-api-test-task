using CodebridgeTestTask.Contract.Responses;
using CodebridgeTestTask.Data.Context;
using CodebridgeTestTask.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodebridgeTestTask.Service.Commands
{
    public class InsertDogCommandHandler : IRequestHandler<InsertDogCommand, DogResponse>
    {
        private readonly CodebridgeTestTaskContext _context;

        public InsertDogCommandHandler(CodebridgeTestTaskContext context)
        {
            _context = context;
        }

        public async Task<DogResponse> Handle(InsertDogCommand request, CancellationToken cancellationToken = default)
        {
            var dog = await GetDogAsync(request.Name, cancellationToken);

            if(dog == null)
            {
                dog = request.InsertDog();
                await _context.AddAsync(dog, cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                return new DogResponse
                {
                    Name = dog.Name,
                    Color = dog.Color,
                    TailLength = dog.TailLength,
                    Weight = dog.Weight
                };
            }
            else
            {
                throw new InvalidOperationException($"Dog with name '{request.Name}' already exists");
            }

        }

        private async Task<Dog> GetDogAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _context.Dogs.SingleOrDefaultAsync(x => x.Name.ToLower().Equals(name.ToLower()), cancellationToken);
        } 
    }
}
