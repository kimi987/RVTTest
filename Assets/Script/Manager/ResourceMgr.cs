using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace RVT
{
    public class ResourceMgr
    {
        private static ResourceMgr _instance;

        public static ResourceMgr Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ResourceMgr();
                    _instance.OnInit();
                }
                    
                return _instance;
            }
        }
        
        private readonly Dictionary<string, AsyncOperationInterface> _handles = new();
        private readonly Dictionary<int, AsyncOperationInterface> _objectHandles = new();
        private readonly HashSet<int> _effectResLocators = new();
        
        public void OnInit()
        {
            Addressables.InitializeAsync().WaitForCompletion();
            //Addressables.WebRequestOverride = EditWebRequestURL;
            
            //check effect
            var op = Addressables.LoadResourceLocationsAsync("Effect");
            op.WaitForCompletion();
            foreach (var locator in op.Result)
                _effectResLocators.Add(locator.PrimaryKey.GetHashCode());
        }
        public void OnDestroy()
        {
        }
            /// <summary>
        /// 同步读取资源
        /// </summary>
        /// <param name="key"></param>
        /// <param name="isDispose"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T LoadResource<T>(string key, bool isDispose = false) where T : class
        {
            if (typeof(GameObject) == typeof(T))
                return LoadResourceInternal<T>(key, isDispose);

            return LoadResourceInternal<System.Object>(key, isDispose) as T;
        }

        private T LoadResourceInternal<T>(string key, bool isDispose = false) where T : class
        {
            if (string.IsNullOrEmpty(key))
                return null;

            if (_handles.TryGetValue(key, out var handle))
            {
                if (handle.IsValid())
                {
                    handle.AddRef();
                    return (T)handle.GetResult();
                }

                _handles.Remove(key);
            }

            var op = Addressables.LoadAssetAsync<T>(key);
            op.WaitForCompletion();

            if (op.Result == null)
            {
                Debug.LogError($"LoadResourceInternal {key} failed, result is null.");
                return null;
            }

            if (isDispose)
            {
                var obj = op.Result;
                Addressables.Release(op);
                return obj;
            }
            
            if (_handles.TryGetValue(key, out handle))
            {
                if (handle.IsValid())
                {
                    Addressables.Release(op);
                    handle.AddRef();
                    return (T)handle.GetResult();
                }
                _handles.Remove(key);
            }
            var hashCode = op.Result.GetHashCode();
            handle = new AsyncOperationHandleRef<T>(ref op, key, hashCode);
            _handles.Add(key, handle);
            _objectHandles.Add(hashCode, handle);

            return (T)handle.GetResult();
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param name="key"></param>
        /// <param name="callback"></param>
        /// <param name="isDispose"></param>
        /// <typeparam name="T"></typeparam>
        public void LoadResourceAsync<T>(string key, Action<T> callback, bool isDispose = false) where T : class
        {
            if (typeof(T) == typeof(GameObject))
                LoadResourceAsyncInternal<T>(key, callback, isDispose);
            else
                LoadResourceAsyncInternal<System.Object>(key, (System.Object obj)=> { callback(obj as T); }, isDispose);
        }
        
        private void LoadResourceAsyncInternal<T>(string key, Action<T> callback, bool isDispose = false) where T : class
        {
            if (string.IsNullOrEmpty(key))
            {
                callback?.Invoke(null);
                return;
            }

            if (_handles.TryGetValue(key, out var handle))
            {
                if (handle.IsValid())
                {
                    handle.AddRef();
                    callback?.Invoke((T)handle.GetResult());
                    return;
                }
                _handles.Remove(key);
            }

            var op = Addressables.LoadAssetAsync<T>(key);
            if (op.Status == AsyncOperationStatus.Failed)
            {
                Debug.LogError("Load res error, res not exist = " + key);
                callback?.Invoke(null);
                return;
            }

            op.Completed += operationHandle =>
            {
                var result = operationHandle.Result;

                if (isDispose || result == null)
                    Addressables.Release(operationHandle);
                else
                {
                    if (_handles.TryGetValue(key, out var handleRef))
                    {
                        if (handleRef.IsValid())
                        {
                            handleRef.AddRef();
                            callback?.Invoke((T)handleRef.GetResult());
                            return;
                        }
                        _handles.Remove(key);
                    }
                    
                    var hashCode = result.GetHashCode();
                    handleRef = new AsyncOperationHandleRef<T>(ref operationHandle, key, hashCode);
                    _handles.Add(key, handleRef);
                    _objectHandles.Add(hashCode, handleRef);
                }
                callback?.Invoke(result);
            };
        }
        
        /// <summary>
        /// 加载Go
        /// </summary>
        /// <param name="path"></param>
        /// <param name="callback"></param>
        /// <param name="isInstance"></param>
        public void LoadGameObjectAsync(string path, Action<GameObject> callback, bool isInstance = false)
        {
            LoadResourceAsync<GameObject>(path, o =>
            {
                if (o == null)
                {
                    Debug.LogError($"Load GameObject Async error {path}");
                    return;
                }
                
                if (isInstance)
                    callback?.Invoke(UnityEngine.Object.Instantiate(o));
                else
                    callback?.Invoke(o);
            });
        }

        /// <summary>
        /// 释放对象
        /// </summary>
        /// <param name="obj"></param>
        public void ReleaseObject(object obj)
        {
            var key = obj.GetHashCode();
            if (_objectHandles.TryGetValue(key, out var handler))
                ReleaseResource(handler.GetKey());
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        /// <param name="key"></param>
        public void ReleaseResource(string key)
        {
            if (_handles.ContainsKey(key))
            {
                if (_handles[key] != null && _handles[key].IsValid())
                {
                    if (_handles[key].Release())
                    {
                        _objectHandles.Remove(_handles[key].GetObjKey());
                        _handles.Remove(key);
                    }
                }
                else
                {
                    _objectHandles.Remove(_handles[key].GetObjKey());
                    _handles.Remove(key);
                }
            }
        }

    }
    
    interface AsyncOperationInterface
    {
        public string GetKey();

        public int GetObjKey();
        public void AddRef();
        public bool IsValid();
        public object GetResult();
        public bool Release();
    }

    
    class AsyncOperationHandleRef<T>: AsyncOperationInterface where T:class
    {
        private AsyncOperationHandle<T> _handle;
        private string _key;
        private int _objKey;
        private int _refCount;
        
        public AsyncOperationHandleRef(ref AsyncOperationHandle<T> handle, string key, int objKey)
        {
            _handle = handle;
            _refCount = 1;
            _key = key;
            _objKey = objKey;
        }

        public string GetKey()
        {
            return _key;
        }
        
        public int GetObjKey()
        {
            return _objKey;
        }
        public void AddRef()
        {
            _refCount++;
        }
        public bool IsValid()
        {
            return _handle.IsValid();
        }

        public object GetResult()
        {
            return _handle.Result;
        }
        
        public bool Release()
        {
            _refCount--;
            if (_refCount <= 0)
            {
                Addressables.Release(_handle);
                return true;
            }

            return false;
        }
  
    }
}