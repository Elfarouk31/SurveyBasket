namespace SurveyBasket.Services
{
    public interface IPollService
    {
        IEnumerable<Poll> GetAll();
        Poll? Get(int pollId);
        Poll Add(Poll poll);
        bool Update(int id, Poll poll);
        bool Delete(int id);
    }
}
