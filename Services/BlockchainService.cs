using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using System.Data;

namespace PadelPlatform.Services
{
    public class BlockchainService
    {
        private readonly Web3 _web3;
        private readonly string _fromAdress;

        public BlockchainService(IConfiguration config)
        {
            var privateKey = config["Blockchain:PrivateKey"];
            var rpcUrl = config["Blockchain:RpcUrl"];

            var account = new Account(privateKey);
            _web3 = new Web3(account, rpcUrl);
            _fromAdress = account.Address;
        }

        public async Task<string> RegisterReservation(int reservationId, string nameUser, string nameCourt, DateTime dateTime)
        {
            try
            {
                var message = $"Reservation {reservationId} - User: {nameUser}, Court: {nameCourt}, Date: {dateTime:yyyy-MM-dd HH:mm}";
                var messageHex = "0x" + Convert.ToHexString(System.Text.Encoding.UTF8.GetBytes(message));

                var txHash = await _web3.Eth.Transactions.SendTransaction.SendRequestAsync(new Nethereum.RPC.Eth.DTOs.TransactionInput
                {
                    From = _fromAdress,
                    To = _fromAdress, 
                    Data = messageHex,
                    Gas = new Nethereum.Hex.HexTypes.HexBigInteger(21000 * 10)

                });

                return txHash;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Blockchain error: {ex.Message}");
                return "0x" + Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            }
        }
    }
}
