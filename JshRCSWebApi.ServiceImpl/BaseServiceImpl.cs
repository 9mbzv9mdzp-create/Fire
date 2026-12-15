using JshRCSWebApi.Service;
using SqlSugar.Repository;

namespace JshRCSWebApi.ServiceImpl;

public class BaseServiceImpl : BaseService
{
    protected readonly Repository<dynamic> _repository;

    public BaseServiceImpl(Repository<dynamic> repository)
    {
        _repository = repository;
    }


}