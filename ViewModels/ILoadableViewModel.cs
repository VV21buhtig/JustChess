// ViewModels/ILoadableViewModel.cs
using SmartChess.Models.Entities;
using System.Threading.Tasks;

namespace SmartChess.ViewModels
{
    public interface ILoadableViewModel
    {
        Task LoadAsync(User? user);
    }
}