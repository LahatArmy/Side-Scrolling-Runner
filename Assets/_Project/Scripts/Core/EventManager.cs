using System;

namespace Project.Core
{
    public static class EventManager
    {
        public static event Action<Project.Managers.GameState, Project.Managers.GameState> OnGameStateChanged;

        public static void RaiseGameStateChanged(Project.Managers.GameState previous, Project.Managers.GameState next)
        {
            OnGameStateChanged?.Invoke(previous, next);
        }
    }
}


