using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace GeneralUtils {
    public class UpdatedList<T> : IUpdatedValue<IList<T>>, IList<T> {
        private readonly UpdatedValue<IList<T>> _value;
        private readonly Func<IList<T>, IList<T>> _setter;
        private readonly bool _setIfNotChanged;
        private readonly Func<T, T> _itemSetter;
        private readonly bool _setItemIfNotChanged;

        public UpdatedList(IList<T> initialValue = null, Func<IList<T>, IList<T>> setter = null,
            bool setIfNotChanged = false, Func<T, T> itemSetter = null, bool setItemIfNotChanged = false) {
            _value = new UpdatedValue<IList<T>>(initialValue ?? new List<T>(), Setter, setIfNotChanged);
            _setter = setter;
            _setIfNotChanged = setIfNotChanged;
            _itemSetter = itemSetter;
            _setItemIfNotChanged = setItemIfNotChanged;
        }

        private IList<T> Setter(IList<T> value) {
            if (value is null) {
                throw new ArgumentOutOfRangeException(nameof(value), null, "Null lists are not allowed!");
            }

            var oldValue = _value.Value;
            if (value != oldValue && value.SequenceEqual(oldValue) && !_setIfNotChanged) {
                return oldValue;
            }

            return _setter == null ? value : _setter(value);
        }

        public IList<T> Value {
            get => this;
            set {
                if (value == this) {
                    return;
                }

                _value.Value = value;
            }
        }

        public IDisposable WaitForChange(Action onDone) {
            return _value.WaitForChange(onDone);
        }

        public IDisposable WaitFor(IList<T> concreteValue, Action onDone) {
            return _value.WaitFor(concreteValue, onDone);
        }

        public IDisposable WaitFor(Func<IList<T>, bool> predicate, Action onDone) {
            return _value.WaitFor(predicate, onDone);
        }

        public IDisposable Subscribe(Action<IList<T>> onChange, bool triggerInitialUpdate = false) {
            return _value.Subscribe(onChange, triggerInitialUpdate);
        }

        public void Unsubscribe(Action<IList<T>> onChange) {
            _value.Unsubscribe(onChange);
        }

        void IUpdatedValue<IList<T>>.Clear() {
            _value.Clear();
        }

        public void Add(T item) {
            _value.Value.Add(item);
            _value.TriggerUpdate();
        }

        void ICollection<T>.Clear() {
            _value.Value.Clear();
            _value.TriggerUpdate();
        }

        public bool Contains(T item) {
            return _value.Value.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex) {
            _value.Value.CopyTo(array, arrayIndex);
        }

        public bool Remove(T item) {
            var removed = _value.Value.Remove(item);
            _value.TriggerUpdate();
            return removed;
        }

        public int Count => _value.Value.Count;
        public bool IsReadOnly => _value.Value.IsReadOnly;

        public IEnumerator<T> GetEnumerator() {
            return _value.Value.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }

        public int IndexOf(T item) {
            return _value.Value.IndexOf(item);
        }

        public void Insert(int index, T item) {
            _value.Value.Insert(index, item);
            _value.TriggerUpdate();
        }

        public void RemoveAt(int index) {
            _value.Value.RemoveAt(index);
            _value.TriggerUpdate();
        }

        public T this[int index] {
            get => _value.Value[index];
            set {
                var oldValue = _value.Value[index];

                var valueToSet = _itemSetter == null ? value : _itemSetter(value);
                if (!_setItemIfNotChanged && (valueToSet?.Equals(oldValue) ?? oldValue == null)) {
                    return;
                }

                _value.Value[index] = valueToSet;
                _value.TriggerUpdate();
            }
        }
    }
}