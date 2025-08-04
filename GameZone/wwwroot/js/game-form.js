$(document).ready(function () {
	$('#Cover').on('change', function () {
		if (this.files && this.files[0]) {
			var reader = new FileReader();
			reader.onload = function (e) {
				$('.cover-preview').attr('src', e.target.result);
			};
			reader.readAsDataURL(this.files[0]);
		}
	});
});