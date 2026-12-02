namespace ModShop.Entities
{
    public sealed class FAQ
    {
        public Guid Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateAt { get; set; }


        //Behavior

        public static FAQ Create(string question , string answer , bool isactive)
        {
            return new FAQ
            {
                Question = question ,
                Answer = answer ,
                IsActive = isactive
            };
        }

        public void Update(string question,string answer, bool isactive)
        {
            Question = question;
            Answer = answer;
            IsActive = isactive;
        }

    }
}
