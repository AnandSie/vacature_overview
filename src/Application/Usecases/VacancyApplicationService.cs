using System;
using Core.Interfaces;

namespace Application.Usecases;

public class VacancyApplicationService(IVacancyRepository vacancyRepository, ICompanyRepository companyRepository)
{
    private IVacancyRepository _vacancyRepository = vacancyRepository;
    private ICompanyRepository _companyRepository = companyRepository;
}
