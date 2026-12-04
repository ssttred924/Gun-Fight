using UnityEngine;
using UnityEngine.Pool; // 使用 Unity 官方物件池型態

namespace GunFight.Surfaces
{
    /// <summary>
    /// 掛在物件池產生的物件上，計時結束後自行歸還所屬的物件池。
    /// </summary>
    public class PooledObject : MonoBehaviour
    {
        //優點
        //1.物件自治（不麻煩別人）：服務的工作變得很單純，它只需要負責「生小孩」跟「把小孩借出去」，不需要在後台開一大堆協程去記錄誰該死、誰該活。物件自己會管好自己的命。
        //2.徹底避免靈異 Bug：協程（Coroutine）是綁在啟動它的腳本上的。如果射線腳本或服務在中途被摧毀、關閉，背景的協程就會斷掉，導致場景上的物件永遠留在那裡變成了孤兒。而 PooledObject 綁在物件自己身上，物件活著鬧鐘就在，絕對能安全回收。
        //3.效能極高：Unity 內建的 Invoke 倒數計時，在底層消耗的效能比每幀跑 Update 或是跑 IEnumerator 的記憶體消耗（GC Alloc）還要低非常多，非常適合彈孔這種極大量出現的特效。

        // 這裡就是「回家的地圖」：記錄自己到底是屬於哪一個池子
        private ObjectPool<GameObject> _myPool;

        // 這裡就是「鬧鐘時間」：設定幾秒後要自動消失
        [SerializeField] private float _lifeTime = 2f;

        /// <summary>
        /// 登記母池並啟動鬧鐘：lifeTime 秒後自動歸還。
        /// 需在物件從池中取出（已啟用）後呼叫，每次取出都要重新呼叫。
        /// </summary>
        /// <param name="pool">所屬的物件池。</param>
        /// <param name="lifeTime">幾秒後歸還。</param>
        public void StartLifetime(ObjectPool<GameObject> pool, float lifeTime)
        {
            _myPool = pool;
            _lifeTime = lifeTime;

            // 先把之前的鬧鐘關掉（預防萬一），再重新定時
            CancelInvoke();
            Invoke(nameof(Recycle), _lifeTime);
        }

        // 被歸還（停用）時取消鬧鐘，避免停用中的物件被重複歸還
        private void OnDisable()
        {
            CancelInvoke();
        }

        // 自我回收：時間到了，鬧鐘響起，執行這個方法
        private void Recycle()
        {
            // 關鍵：不需要別人來關我，我自己向我的母池報到，母池就會把我 SetActive(false) 隱藏
            if (_myPool != null)
                _myPool.Release(gameObject);
        }
    }
}
