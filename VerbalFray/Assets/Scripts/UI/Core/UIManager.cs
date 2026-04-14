using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace VerbalFray.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [SerializeField] private UIPanel initialPanel;
        [SerializeField] private List<UIPanel> panels = new List<UIPanel>();

        private Dictionary<System.Type, UIPanel> _panelDictionary = new Dictionary<System.Type, UIPanel>();
        private Stack<UIPanel> _panelStack = new Stack<UIPanel>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Initialize dictionary
            foreach (var panel in panels)
            {
                _panelDictionary.Add(panel.GetType(), panel);
            }
        }

        private void Start()
        {
            if (initialPanel != null)
            {
                OpenPanel(initialPanel.GetType());
            }
        }

        public T GetPanel<T>() where T : UIPanel
        {
            if (_panelDictionary.TryGetValue(typeof(T), out var panel))
            {
                return (T)panel;
            }
            return null;
        }

        public void OpenPanel(System.Type panelType, bool stack = true)
        {
            if (_panelDictionary.TryGetValue(panelType, out var panel))
            {
                if (stack && _panelStack.Count > 0)
                {
                    // Optionally hide the clinical panel beneath
                    // _panelStack.Peek().Hide(); 
                }

                panel.Show();
                if (stack) _panelStack.Push(panel);
            }
        }

        public void CloseTopPanel()
        {
            if (_panelStack.Count > 0)
            {
                UIPanel top = _panelStack.Pop();
                top.Hide();

                if (_panelStack.Count > 0)
                {
                    _panelStack.Peek().Show();
                }
            }
        }
    }
}
