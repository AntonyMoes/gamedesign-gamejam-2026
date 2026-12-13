using System.Collections.Generic;
using System.Linq;
using _Game.Scripts.Checks;
using _Game.Scripts.Drag;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class RuleBook : MonoBehaviour, IDraggable {
        [SerializeField] private Draggable _draggable;
        public Draggable Draggable => _draggable;
        
        [SerializeField] private Transform[] _pageContainers;
        [SerializeField] private GameObject _turnLeft;
        [SerializeField] private GameObject _turnRight;
        [SerializeField] private string _pageTurnTrack = "Перелистывание страницы";
        [SerializeField] private float _pageTurnVolume = 0.5f;

        private int _currentPage;
        private RulePage[] _pages;
        private readonly List<RulePage> _instantiatedPages = new();

        public IEnumerable<CheckableRule> Rules => _pages.SelectMany(page => page.Rules);

        public void SetPages(RulePage[] pages) {
            _pages = pages;
            SetPage(0);
        }

        public void SwitchPage(int delta) {
            SetPage(_currentPage + delta * _pageContainers.Length);
            AudioController.Instance.Play(_pageTurnTrack, _pageTurnVolume);
        }

        private void SetPage(int index) {
            _currentPage = index;

            foreach (var instantiatedPage in _instantiatedPages) {
                Destroy(instantiatedPage.gameObject);
            }
            _instantiatedPages.Clear();
            
            for (var i = 0; i < _pageContainers.Length; i++) {
                var container = _pageContainers[i];

                var pageIndex = index + i;
                if (pageIndex >= _pages.Length) {
                    break;
                }

                var page = Instantiate(_pages[pageIndex], container);
                _instantiatedPages.Add(page);
            }

            _turnLeft.SetActive(index > 0);
            _turnRight.SetActive(index + _pageContainers.Length < _pages.Length);
        }
    }
}