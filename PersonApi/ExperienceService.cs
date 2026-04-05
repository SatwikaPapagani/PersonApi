namespace PersonApi
{
    public class ExperienceService
    {
        public string GetExperienceMessage(Person person)
        {
            return person.Age > 25 ? "Experienced" : "Learning Phase";
        }
    }
}
