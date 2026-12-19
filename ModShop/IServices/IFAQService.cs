using ModShop.Entities;

namespace ModShop.IServices
{
    public interface IFaqService
    {
        Guid Create(string question, string answer, bool isactive);

        void Update(Guid id, string question, string answer, bool isactive);
        void Delete(Guid id);
        Faq? Get(Guid id);
        List<Faq> GetAll();
    }
}
