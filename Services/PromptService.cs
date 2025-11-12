using GS_Micro.Models;
using GS_Micro.Data;

namespace GS_Micro.Services
{
    public class PromptService
    {
        private readonly PromptRepository _repository;

        public PromptService(PromptRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Prompt> GetAll() => _repository.GetAll();
        public Prompt GetById(int id) => _repository.GetById(id);
        public void Add(Prompt prompt) => _repository.Add(prompt);
        public void Update(Prompt prompt) => _repository.Update(prompt);
        public void Delete(int id) => _repository.Delete(id);
    }
}
