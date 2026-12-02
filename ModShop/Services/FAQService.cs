using ModShop.Data;
using ModShop.Entities;
using ModShop.IServices;

namespace ModShop.Services
{
    internal sealed class FAQService : IFAQService
    {
        private readonly ModShopDbContext DBContext;

        public FAQService(ModShopDbContext DBContext)
        {
            this.DBContext = DBContext;
        }
        public Guid Create(string question, string answer, bool isactive)
        {
            var fAQ = FAQ.Create(question, answer, isactive);
            DBContext.Add(fAQ);
            DBContext.SaveChanges();
            return fAQ.Id;
        }

        public void Delete(Guid id)
        {
            var fAQ = DBContext.FAQ.Where(d => d.Id == id).FirstOrDefault();
            DBContext.Remove(fAQ);
            DBContext.SaveChanges();
        }

        public FAQ? Get(Guid id)
        {
            var read = DBContext.FAQ.Where(d => d.Id == id).FirstOrDefault();
            return read;
        }

        public List<FAQ> GetAll()
        {
            var readall = DBContext.FAQ.ToList();
            return readall;

        }

        public void Update(Guid id, string question, string answer, bool isactive)
        {
            var fAQ = DBContext.FAQ.Where(f => f.Id == id).FirstOrDefault();
            fAQ.Update(question, answer, isactive);
            DBContext.FAQ.Update(fAQ);
            DBContext.SaveChanges();
        }
    }
}
