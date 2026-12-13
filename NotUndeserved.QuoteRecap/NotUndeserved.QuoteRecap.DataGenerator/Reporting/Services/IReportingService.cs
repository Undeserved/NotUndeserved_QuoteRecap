namespace NotUndeserved.QuoteRecap.DataGenerator.Reporting.Services {
    public interface IReportingService<T> where T : class {
        public IReadOnlyList<T> Generate();
    }
}
