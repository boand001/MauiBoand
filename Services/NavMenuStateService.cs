using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiBoand.Services
{
    public class NavMenuStateService
    {
        public bool IsNavMenuVisible { get; private set; } = false;
        public event Action? OnChange;

        public void ShowNavMenu()
        {
            IsNavMenuVisible = true;
            NotifyStateChanged();
        }

        public void HideNavMenu()
        {
            IsNavMenuVisible = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
