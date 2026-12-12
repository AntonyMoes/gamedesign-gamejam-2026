using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Game.Scripts.UI {
    public static class ScreenUIPointer {
        private static readonly List<RaycastResult> Results = new();

        public static bool IsOverScreenUI() {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) {
                return false;
            }

            var pointerData = new PointerEventData(eventSystem) {
                position = Input.mousePosition
            };

            Results.Clear();
            eventSystem.RaycastAll(pointerData, Results);

            foreach (var result in Results) {
                if (result.module is GraphicRaycaster raycaster
                    && raycaster.TryGetComponent<Canvas>(out var canvas)
                    && canvas.renderMode != RenderMode.WorldSpace) {
                    return true;
                }
            }

            return false;
        }
    }
}
