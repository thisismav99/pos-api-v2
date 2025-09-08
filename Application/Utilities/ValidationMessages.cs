namespace Application.Utilities
{
    public static class ValidationMessages
    {
        #region Global
        public const string RequiredField = "This is a required field";
        public const string MaxLengthExceeded = "The max characters length has exceeded";
        #endregion

        #region Product
        public const string PriceNotInRange = "The Price must be between 0.01 and 9999999999999999.99";
        public const string CurrencyIdIsEmpty = "The Currency Id is an empty GUID";
        public const string ProductTypeIdIsEmpty = "The Product Type Id is an empty GUID"; 
        #endregion
    }
}
