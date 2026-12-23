namespace RRHHVacationManagement.Services
{
    public static class BusinessDayCalculator
    {
        public static int Calculate(
            DateOnly startDate,
            DateOnly endDate)
        {
            if (startDate > endDate)
            {
                throw new ArgumentException(
                    "Start date cannot be after end date.");
            }

            int businessDays = 0;

            for (var date = startDate;
                 date <= endDate;
                 date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday &&
                    date.DayOfWeek != DayOfWeek.Sunday)
                {
                    businessDays++;
                }
            }

            return businessDays;
        }
    }
}