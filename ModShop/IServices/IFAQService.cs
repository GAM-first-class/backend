using ModShop.Entities;

namespace ModShop.IServices
{
    public interface IFAQService
    {
        Guid Create(string question, string answer, bool isactive);

        void Update(Guid id, string question, string answer, bool isactive);
        void Delete(Guid id);
        FAQ? Get(Guid id);
        List<FAQ> GetAll();
    }
}
