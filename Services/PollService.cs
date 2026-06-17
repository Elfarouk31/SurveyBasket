namespace SurveyBasket.Services
{
    public class PollService : IPollService
    {
        private static readonly List<Poll> _polls =
        [
            new Poll 
            { 
                Id = 1,
                Title = "Favorite Programming Language",
                Description = "Vote for your favorite programming language."
            },
            new Poll 
            {
                Id = 2,
                Title = "Best Web Framework",
                Description = "Vote for the best web framework."
            },
            new Poll
            { 
                Id = 3,
                Title = "Preferred Database",
                Description = "Vote for your preferred database."
            }
        ];


        public IEnumerable<Poll> GetAll()
        {
            return _polls;
        }

        public Poll Add(Poll poll)
        {
            if (poll == null)
                throw new ArgumentNullException(nameof(poll));

            if (_polls.Any(p => p.Id == poll.Id))
                throw new InvalidOperationException("A poll with the same ID already exists.");

            _polls.Add(poll);
            return poll;
        }

        public Poll? Get(int pollId)
        {
            return _polls.SingleOrDefault(p => p.Id == pollId);
        }

        public bool Update(int id, Poll poll)
        {
            var existingPoll = Get(id);
            if (existingPoll == null)
                return false;

            existingPoll.Title = poll.Title;
            existingPoll.Description = poll.Description;

            return true;
        }

        public bool Delete(int pollId)
        {
            var poll = Get(pollId);
            if (poll == null)
                return false;
            _polls.Remove(poll);
            return true;
        }
    }
}
