namespace Mono.Debugger.Soft
{
	// QCLR: stands in for Microsoft.FileFormats.PE.PdbChecksum (that package isn't on nuget.org)
	public sealed class PdbChecksum
	{
		public PdbChecksum (string algorithmName, byte[] checksum)
		{
			AlgorithmName = algorithmName;
			Checksum = checksum;
		}

		public string AlgorithmName { get; }

		public byte[] Checksum { get; }
	}
}
