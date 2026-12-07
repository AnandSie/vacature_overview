using System;
using Core.Interfaces;

namespace Application.Usecases;

public class CompanyApplicationService(ICompanyRepository companyRepository, IVacancyRepository vacancyRepository)
{
    private ICompanyRepository _companyRepository = companyRepository;
    private IVacancyRepository _vacancyRepository = vacancyRepository;
}
