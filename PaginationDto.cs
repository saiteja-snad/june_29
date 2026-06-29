namespace SNAD_Developers_Employee_Management.DTOS
{
    public class PaginationDto
    {
        private int pageNumber;
        private int pageSize;

        public int PageNumber { get => pageNumber; set => pageNumber = value; }
        public int PageSize { get => pageSize; set => pageSize = value; }
    }
}
