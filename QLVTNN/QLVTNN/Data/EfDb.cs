namespace QLVTNN.Data
{
    public static class EfDb
    {
        public static QlvtuDbContext Create()
        {
            return new QlvtuDbContext();
        }
    }
}
