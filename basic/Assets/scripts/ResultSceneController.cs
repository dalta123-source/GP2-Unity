using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiningForge
{
    public sealed class ResultSceneController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text resultBodyText;
        [SerializeField] private Button goShopButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button titleButton;

        private void Awake()
        {
            MiningForgeBootstrap.EnsureInitialized();

            if (goShopButton != null) goShopButton.onClick.AddListener(() => SceneManager.LoadScene(MiningForgeBootstrap.ShopSceneName));
            if (replayButton != null)
            {
                replayButton.onClick.AddListener(() =>
                {
                    MiningForgeBootstrap.BeginNewSession();
                    SceneManager.LoadScene(MiningForgeBootstrap.PlaySceneName);
                });
            }

            if (titleButton != null) titleButton.onClick.AddListener(() => SceneManager.LoadScene(MiningForgeBootstrap.TitleSceneName));
            RenderResult();
        }

        private void RenderResult()
        {
            if (resultBodyText == null)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"총 채굴 완료 횟수: {MiningForgeBootstrap.SessionClicks}회");
            sb.AppendLine(
                $"이번 판 획득 광석 -> 돌:{MiningForgeBootstrap.SessionMinedOres[OreKind.Stone]} " +
                $"구리:{MiningForgeBootstrap.SessionMinedOres[OreKind.Copper]} " +
                $"석탄:{MiningForgeBootstrap.SessionMinedOres[OreKind.Coal]} " +
                $"철광석:{MiningForgeBootstrap.SessionMinedOres[OreKind.Iron]} " +
                $"보석:{MiningForgeBootstrap.SessionMinedOres[OreKind.Gem]}");
            sb.AppendLine($"제작한 무기/장신구: {MiningForgeBootstrap.SessionCraftedCount}개");
            sb.AppendLine($"대장간 판매 수익: {MiningForgeBootstrap.SessionEarnedGold} G");
            sb.Append($"현재 보유 골드: {MiningForgeBootstrap.Gold} G");
            resultBodyText.text = sb.ToString();
        }
    }
}
